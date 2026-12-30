using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class GameRound : MonoBehaviour
{
    [SerializeField] private float _revealSeconds = 3f;
    [SerializeField] private float _matchDelaySeconds = 1f;
    [SerializeField] private float _shuffleAfterSeconds = 28.5f;
    [SerializeField] private float _shuffleMoveDelaySeconds = 1.5f;
    [SerializeField] private float _shuffleMessageSeconds = 3f;

    private readonly List<Card> _cards = new List<Card>();
    private readonly List<Card> _openedCards = new List<Card>();

    private CardsSpawner _spawner;
    private GameJudge _hud;
    private MessageController _messages;
    private Pause _pause;
    private Camera _worldCamera;
    private GameRules _rules;

    private RoundPhase _phase = RoundPhase.Starting;
    private RoundPhase _phaseBeforePause;
    private Coroutine _sequence;
    private float _timeRemaining;
    private float _activeElapsed;
    private int _movesRemaining;
    private bool _shuffleDone;
    private int _lastPointerFrame = -1;

    public bool IsPaused => _phase == RoundPhase.Paused;
    public RoundPhase Phase => _phase;

    private void Awake()
    {
        _rules = GameSession.Rules;
        _spawner = GetComponent<CardsSpawner>();
        _hud = GetComponent<GameJudge>();
        _messages = GetComponent<MessageController>();
        _pause = FindAnyObjectByType<Pause>();
        _worldCamera = Camera.main;

        _timeRemaining = _rules.TimeLimitSeconds;
        _movesRemaining = _rules.MoveLimit;
    }

    private void Start()
    {
        _spawner.CreateBoard(_rules, _cards, transform);
        _hud.Initialize(_rules.GroupSize, _movesRemaining, _timeRemaining);

        _phase = RoundPhase.Reveal;
        _sequence = StartCoroutine(RevealRoutine());
    }

    private void Update()
    {
        if (_phase != RoundPhase.Playing && _phase != RoundPhase.Resolving)
            return;

        float deltaTime = Time.deltaTime;
        _timeRemaining -= deltaTime;
        _activeElapsed += deltaTime;
        _hud.SetTime(_timeRemaining);

        if (RoundRules.TimeExpired(_timeRemaining))
        {
            _timeRemaining = 0f;
            Finish(false);
            return;
        }

        if (_phase == RoundPhase.Playing)
        {
            if (ShouldShuffle())
            {
                BeginShuffle();
                return;
            }

            HandlePointer();
        }
    }

    public bool TogglePause()
    {
        if (_phase == RoundPhase.Paused)
        {
            _phase = _phaseBeforePause;
            Time.timeScale = 1f;
            return false;
        }

        if (_phase != RoundPhase.Playing &&
            _phase != RoundPhase.Resolving &&
            _phase != RoundPhase.Reveal &&
            _phase != RoundPhase.Shuffling)
        {
            return false;
        }

        _phaseBeforePause = _phase;
        _phase = RoundPhase.Paused;
        Time.timeScale = 0f;
        return true;
    }

    private bool ShouldShuffle()
    {
        return !_shuffleDone &&
               _shuffleAfterSeconds > 0f &&
               _activeElapsed >= _shuffleAfterSeconds;
    }

    private void HandlePointer()
    {
        if (!TryReadPress(out Vector2 screenPosition))
            return;

        HandleScreenPosition(screenPosition);
    }

    public void HandleScreenPosition(Vector2 screenPosition)
    {
        if (!RoundRules.AcceptsFieldInput(_phase) || _worldCamera == null)
            return;

        if (_lastPointerFrame == Time.frameCount)
            return;
        _lastPointerFrame = Time.frameCount;

        Vector2 worldPosition = _worldCamera.ScreenToWorldPoint(screenPosition);

        for (int i = _cards.Count - 1; i >= 0; i--)
        {
            Card card = _cards[i];
            if (!card.IsBackSide && card.Contains(worldPosition))
                return;

            if (card.IsBackSide && card.Contains(worldPosition))
            {
                OpenCard(card);
                return;
            }
        }
    }

    private static bool TryReadPress(out Vector2 screenPosition)
    {
        // UI Toolkit не отменяет события Input System, но Pointer.current может
        // переключиться на другое устройство. Поэтому явно проверяем активные
        // указатели мыши и касания, не обрабатывая одно нажатие дважды.
        Pointer pointer = Pointer.current;
        if (pointer != null && pointer.press.wasPressedThisFrame)
        {
            screenPosition = pointer.position.ReadValue();
            return true;
        }

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            screenPosition = mouse.position.ReadValue();
            return true;
        }

        Touchscreen touchscreen = Touchscreen.current;
        if (touchscreen != null && touchscreen.primaryTouch.press.wasPressedThisFrame)
        {
            screenPosition = touchscreen.primaryTouch.position.ReadValue();
            return true;
        }

        screenPosition = default;
        return false;
    }

    private void OpenCard(Card card)
    {
        _openedCards.Add(card);
        card.Flip(true);

        if (_openedCards.Count == _rules.GroupSize)
        {
            _phase = RoundPhase.Resolving;
            _sequence = StartCoroutine(ResolveRoutine());
        }
    }

    private IEnumerator RevealRoutine()
    {
        foreach (Card card in _cards)
            card.Flip(true);

        yield return new WaitForSeconds(_revealSeconds);

        float closeDuration = 0f;
        foreach (Card card in _cards)
            closeDuration = Mathf.Max(closeDuration, card.Flip(false));

        yield return new WaitForSeconds(closeDuration);

        foreach (Card card in _cards)
            card.CompleteFlip(false);

        _sequence = null;
        if (_phase == RoundPhase.Reveal)
            _phase = RoundPhase.Playing;
    }

    private IEnumerator ResolveRoutine()
    {
        yield return new WaitForSeconds(_matchDelaySeconds);

        bool isMatch = CardsMatch();
        if (isMatch)
        {
            foreach (Card card in _openedCards)
            {
                _cards.Remove(card);
                Destroy(card.gameObject);
            }

            _openedCards.Clear();
            _movesRemaining--;
            _hud.SetMoves(_movesRemaining);

            RoundOutcome outcome = RoundRules.AfterResolution(_cards.Count == 0, _movesRemaining);
            if (outcome != RoundOutcome.Continue)
            {
                Finish(outcome == RoundOutcome.Won);
                yield break;
            }

            _sequence = null;
            _phase = RoundPhase.Playing;
            yield break;
        }

        float closeDuration = 0f;
        foreach (Card card in _openedCards)
            closeDuration = Mathf.Max(closeDuration, card.Flip(false));

        _movesRemaining--;
        _hud.SetMoves(_movesRemaining);

        yield return new WaitForSeconds(closeDuration);

        foreach (Card card in _openedCards)
            card.CompleteFlip(false);
        _openedCards.Clear();

        RoundOutcome mismatchOutcome = RoundRules.AfterResolution(false, _movesRemaining);
        if (mismatchOutcome == RoundOutcome.Lost)
        {
            Finish(false);
            yield break;
        }

        _sequence = null;
        _phase = RoundPhase.Playing;
    }

    private bool CardsMatch()
    {
        int firstIndex = _openedCards[0].Index;
        for (int i = 1; i < _openedCards.Count; i++)
        {
            if (_openedCards[i].Index != firstIndex)
                return false;
        }

        return true;
    }

    private void BeginShuffle()
    {
        _shuffleDone = true;
        _phase = RoundPhase.Shuffling;
        _sequence = StartCoroutine(ShuffleRoutine());
    }

    private IEnumerator ShuffleRoutine()
    {
        foreach (Card card in _openedCards)
            card.Flip(false);
        _openedCards.Clear();

        _messages.ShowShuffle();
        float moveDelay = Mathf.Min(_shuffleMoveDelaySeconds, _shuffleMessageSeconds);

        yield return new WaitForSeconds(moveDelay);

        foreach (Card card in _cards)
            card.CompleteFlip(false);

        _spawner.ShufflePositions(_cards);

        yield return new WaitForSeconds(Mathf.Max(0f, _shuffleMessageSeconds - moveDelay));

        _messages.HideShuffle();
        _sequence = null;

        if (_phase == RoundPhase.Shuffling)
            _phase = RoundPhase.Playing;
    }

    private void Finish(bool won)
    {
        if (_phase == RoundPhase.Won || _phase == RoundPhase.Lost)
            return;

        if (_sequence != null)
        {
            StopCoroutine(_sequence);
            _sequence = null;
        }

        _phase = won ? RoundPhase.Won : RoundPhase.Lost;
        _hud.SetTime(_timeRemaining);
        _hud.ShowResult(won);
        _pause?.HandleGameEnded();

        Time.timeScale = 0f;
    }
}
