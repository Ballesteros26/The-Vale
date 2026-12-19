namespace UnityEngine.UIElements;

internal class RuntimePanel(ScriptableObject ownerObject, EventDispatcher dispatcher = null) : Panel(ownerObject, ContextType.Player, dispatcher)
{
	internal RenderTexture targetTexture = null;

	public override void Repaint(Event e)
	{
		if (targetTexture == null)
		{
			base.clearFlags = PanelClearFlags.Depth;
			base.Repaint(e);
			return;
		}
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = targetTexture;
		base.clearFlags = PanelClearFlags.All;
		base.Repaint(e);
		RenderTexture.active = active;
	}
}
