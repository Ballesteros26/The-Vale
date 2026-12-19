using System.Collections;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath;

internal class Function : AstNode
{
	public enum FunctionType
	{
		FuncLast = 0,
		FuncPosition = 1,
		FuncCount = 2,
		FuncID = 3,
		FuncLocalName = 4,
		FuncNameSpaceUri = 5,
		FuncName = 6,
		FuncString = 7,
		FuncBoolean = 8,
		FuncNumber = 9,
		FuncTrue = 10,
		FuncFalse = 11,
		FuncNot = 12,
		FuncConcat = 13,
		FuncStartsWith = 14,
		FuncContains = 15,
		FuncSubstringBefore = 16,
		FuncSubstringAfter = 17,
		FuncSubstring = 18,
		FuncStringLength = 19,
		FuncNormalize = 20,
		FuncTranslate = 21,
		FuncLang = 22,
		FuncSum = 23,
		FuncFloor = 24,
		FuncCeiling = 25,
		FuncRound = 26,
		FuncUserDefined = 27
	}

	private FunctionType functionType;

	private ArrayList argumentList;

	private string name;

	private string prefix;

	internal static XPathResultType[] ReturnTypes = new XPathResultType[28]
	{
		XPathResultType.Number,
		XPathResultType.Number,
		XPathResultType.Number,
		XPathResultType.NodeSet,
		XPathResultType.String,
		XPathResultType.String,
		XPathResultType.String,
		XPathResultType.String,
		XPathResultType.Boolean,
		XPathResultType.Number,
		XPathResultType.Boolean,
		XPathResultType.Boolean,
		XPathResultType.Boolean,
		XPathResultType.String,
		XPathResultType.Boolean,
		XPathResultType.Boolean,
		XPathResultType.String,
		XPathResultType.String,
		XPathResultType.String,
		XPathResultType.Number,
		XPathResultType.String,
		XPathResultType.String,
		XPathResultType.Boolean,
		XPathResultType.Number,
		XPathResultType.Number,
		XPathResultType.Number,
		XPathResultType.Number,
		XPathResultType.Any
	};

	public override AstType Type => AstType.Function;

	public override XPathResultType ReturnType => ReturnTypes[(int)functionType];

	public FunctionType TypeOfFunction => functionType;

	public ArrayList ArgumentList => argumentList;

	public string Prefix => prefix;

	public string Name => name;

	public Function(FunctionType ftype, ArrayList argumentList)
	{
		functionType = ftype;
		this.argumentList = new ArrayList(argumentList);
	}

	public Function(string prefix, string name, ArrayList argumentList)
	{
		functionType = FunctionType.FuncUserDefined;
		this.prefix = prefix;
		this.name = name;
		this.argumentList = new ArrayList(argumentList);
	}

	public Function(FunctionType ftype)
	{
		functionType = ftype;
	}

	public Function(FunctionType ftype, AstNode arg)
	{
		functionType = ftype;
		argumentList = new ArrayList();
		argumentList.Add(arg);
	}
}
