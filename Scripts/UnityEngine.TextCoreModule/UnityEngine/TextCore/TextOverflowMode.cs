using UnityEngine.Bindings;

namespace UnityEngine.TextCore;

[VisibleToOtherModules(new string[] { "UnityEngine.UIElementsModule" })]
internal enum TextOverflowMode
{
	Overflow = 0,
	Ellipsis = 1,
	Masking = 2,
	Truncate = 3,
	ScrollRect = 4,
	Page = 5,
	Linked = 6
}
