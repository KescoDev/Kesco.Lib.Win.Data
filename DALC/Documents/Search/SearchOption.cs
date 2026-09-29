using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Windows.Forms;
using System.Xml;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search
{
	public class SearchOption
	{
		protected string emptyValueText;

		public String[] NegativeOption
		{
			get; internal set;
		}

		public String[] NegativeValueOption
		{
			get; internal set;
		}

		private static Dictionary<string, Type> map;
		private static Dictionary<string, Type> subsmap;
		private static Dictionary<string, Type> sepmap;

		protected XmlElement el;
		protected int groupID;
		protected int groupIndex;

		[Localizable(true)] private OptionAttribute meta;
		protected string shortTextPrefix;
		protected string shortTextPostfix;
		protected string htmlPrefix;
		protected string htmlPostfix;
		protected string htmlLinkPrefix;
		protected string htmlLinkPostfix;
		protected string htmlItemPrefix;
		protected string htmlItemPostfix;
		protected string textItemPrefix;
		protected string textItemPostfix;
		protected string errorText;

		private ResourceManager resources;

		internal ResourceManager Resources => resources ?? (resources = new ResourceManager(GetType()));

		protected SearchOption(XmlElement el)
		{
			try
			{
				if (el?.OuterXml is null)
					return;

				var resourceManager = new ResourceManager(typeof(SearchOption));
				this.el = el;
				var type = GetType();
				meta = GetMeta(type);

				groupID = 0;
				emptyValueText = resourceManager.GetString("emptyValueText");

				errorText = "";

				htmlLinkPrefix = "[<A href=#" + Meta.Name + ">";
				htmlLinkPostfix = "</A>]";

				htmlItemPrefix = "<i>";
				htmlItemPostfix = "</i>";

				textItemPrefix = "";
				textItemPostfix = "";

				shortTextPrefix = Meta.Description;
				shortTextPostfix = "";

				htmlPrefix = Meta.Description;
				htmlPostfix = "";
			}
			catch (Exception ex)
			{
				Env.WriteToLog(ex, el.OuterXml ?? "Пусто");
			}
		}

		#region ACCESSORS
		[Localizable(true)]
		public OptionAttribute Meta => meta;

		public int GroupID => groupID;
		#endregion

		#region STATIC
		static SearchOption()
		{
			map = new Dictionary<string, Type>();
			subsmap = new Dictionary<string, Type>();
			sepmap = new Dictionary<string, Type>();
			var types = typeof(SearchOption).Assembly.GetTypes();

			foreach (Type type in types)
			{
				if (!type.IsSubclassOf(typeof(SearchOption)))
					continue;
				
				OptionAttribute meta = GetMeta(type);

				if (meta == null)
					continue;
				map.Add(meta.Name, type);
				
				if (meta.MainOption != null)
					subsmap.Add(meta.Name, meta.MainOption);
				
				SeparateOptionAttribute sep = GetSeparete(type);
				
				if (sep != null)
					sepmap.Add(sep.Name, sep.SeparateType);
			}
		}

		private static Type GetOptionType(string name)
		{
			return map.ContainsKey(name) ? (Type)map[name] : typeof(SearchOption);
		}

		public static OptionAttribute GetMeta(Type type)
		{
			OptionAttribute[] attr = (OptionAttribute[])type.GetCustomAttributes(typeof(OptionAttribute), false);
			return attr.Length == 1 ? attr[0] : null;
		}

		public static SeparateOptionAttribute GetSeparete(Type type)
		{
			SeparateOptionAttribute[] attr = (SeparateOptionAttribute[])type.GetCustomAttributes(typeof(SeparateOptionAttribute), false);
			return attr.Length == 1 ? attr[0] : null;
		}

		public List<Type> GetSepOptions()
		{
			var types = sepmap.Where(x => x.Key == this.Meta.Name).Select(x => x.Value).ToList();
			return types.Count > 0 ? types : null;
		}

		public List<string> GetExtOptions()
		{
			var types = sepmap.Where(x => x.Value == this.GetType()).Select(x => x.Key).ToList();
			return types.Count > 0 ? types : null;
		}

		public List<string> GetSubOptionNames()
		{
			var types = subsmap.Where(x => x.Value == this.GetType()).Select(x => x.Key).ToList();
			return types.Count > 0 ? types : null;
		}

		public static SearchOption CreateOption(XmlElement el)
		{
			var attribute = el.GetAttribute("name");
			Type type = GetOptionType(attribute);
			var args = new object[] { el };
			const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;

			try
			{
				var res = (SearchOption)Activator.CreateInstance(type, flags, null, args, null);

				return res;
			}
			catch
			{
				return (SearchOption)Activator.CreateInstance(typeof(UnsupportedOption), flags, null, args, null);
			}
		}
		#endregion

		public virtual string GetHTML()
		{
			return htmlPrefix + htmlPostfix;
		}

		public virtual string GetShortText()
		{
			return shortTextPrefix + shortTextPostfix;
		}

		public virtual string GetText()
		{
			return htmlPrefix + htmlPostfix;
		}

		public virtual string GetItemText(string key)
		{
			return key;
		}

		public virtual string GetSQL(bool throwOnError)
		{
			return "";
		}

		protected virtual string GetSQLCondition(string pattern)
		{
			return pattern;
		}

		protected virtual string GetSQLParameter(string key)
		{
			return key;
		}

		/// <summary>
		/// Определяет, используктся ли пустое значение.
		/// </summary>
		public virtual bool HasEmpty()
		{
			return false;
		}

		public virtual bool IsValid()
		{
			return true;
		}

		public virtual bool OpenWindow()
		{
			return true;
		}

		public virtual string GetErrorString()
		{
			return errorText;
		}

		public static string GetMap()
		{
			String s = "";

			foreach (string key in map.Keys)
			{
				OptionAttribute meta = GetMeta(GetOptionType(key));
				s += key + ";" + map[key] + ";" + meta.Description + "\n";
			}

			return s;
		}

		public virtual bool IsSeparate()
		{
			if (el.HasAttribute("Separate"))
				return true.ToString().Equals(el.GetAttribute("Separate"));
			else
				return true;
		}

		internal bool IsSubOption()
		{
			return subsmap.ContainsKey(this.Meta.Name);
		}
	}
}