#define UNITY_ASSERTIONS
using System.Collections.Generic;

namespace UnityEngine.UIElements;

internal class StyleVariableContext
{
	public static readonly StyleVariableContext none = new StyleVariableContext();

	private int m_VariableHash;

	private List<StyleVariable> m_Variables;

	public void Add(StyleVariable sv)
	{
		m_Variables.Add(sv);
		m_VariableHash = ((m_Variables.Count == 0) ? sv.GetHashCode() : ((m_VariableHash * 397) ^ sv.GetHashCode()));
	}

	public void AddInitialRange(StyleVariableContext other)
	{
		if (other.m_Variables.Count > 0)
		{
			Debug.Assert(m_Variables.Count == 0);
			m_VariableHash = other.m_VariableHash;
			m_Variables.AddRange(other.m_Variables);
		}
	}

	public void Clear()
	{
		if (m_Variables.Count > 0)
		{
			m_Variables.Clear();
			m_VariableHash = 0;
		}
	}

	public StyleVariableContext()
	{
		m_Variables = new List<StyleVariable>();
		m_VariableHash = 0;
	}

	public StyleVariableContext(StyleVariableContext other)
	{
		m_Variables = new List<StyleVariable>(other.m_Variables);
		m_VariableHash = other.m_VariableHash;
	}

	public bool TryFindVariable(string name, out StyleVariable v)
	{
		for (int num = m_Variables.Count - 1; num >= 0; num--)
		{
			if (m_Variables[num].name == name)
			{
				v = m_Variables[num];
				return true;
			}
		}
		v = default;
		return false;
	}

	public int GetVariableHash()
	{
		return m_VariableHash;
	}
}
