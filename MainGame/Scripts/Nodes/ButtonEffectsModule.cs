using Godot;

[GlobalClass] // Equivalent to class_name ButtonEffectsModule
public partial class ButtonEffectsModule : Node
{
    [Export] public Tween.EaseType EaseType { get; set; }
    [Export] public Tween.TransitionType TransType { get; set; }
    [Export] public float AnimationDuration { get; set; } = 0.1f;
    [Export] public Vector2 ScaleAmount { get; set; } = new Vector2(1.1f, 1.1f);

    private Button _button;
    private Tween _tween;

    public override void _Ready()
    {
        _button = GetParent<Button>();

        _button.MouseEntered += () => OnMouseHovered(true);
        _button.MouseExited += () => OnMouseHovered(false);

        _button.PivotOffsetRatio = new Vector2(0.5f, 0.5f);
    }

    private void OnMouseHovered(bool hovered)
    {
        if (_tween != null && IsInstanceValid(_tween))
        {
            _tween.Kill();
        }

        if (!_button.Disabled)
        {
            _tween = CreateTween();
            _tween.SetEase(EaseType);
            _tween.SetTrans(TransType);

            Vector2 targetScale = hovered ? ScaleAmount : Vector2.One;
            _tween.TweenProperty(_button, "scale", targetScale, AnimationDuration);
        }
    }
}
