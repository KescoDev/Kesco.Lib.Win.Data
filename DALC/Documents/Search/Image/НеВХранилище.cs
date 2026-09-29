using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Xml;
using Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Image
{
	/// <summary>
	/// Summary description for НеВХранилище
	/// </summary>
	[Option("Image.НеВХранилище", typeof(НеВХранилище))]
	public class НеВХранилище : ValueOption
	{
		protected НеВХранилище(XmlElement el)
			: base(el)
		{
			emptyValueText = Resources.GetString("emptyValueText");
			shortTextPrefix = Resources.GetString("shortTextPrefix");
			shortTextPostfix = string.Empty;

			htmlPrefix = Resources.GetString("htmlPrefix");
			htmlPostfix = string.Empty;

			textItemPrefix = "[";
			textItemPostfix = "]";
		}

		public override string GetItemText(string key)
		{
			return Regex.IsMatch(key, "^\\d+$")
					   ? GetName(int.Parse(key))
					   : key;
		}

		public override bool OpenWindow()
		{
			return false;
		}

		public override string GetSQL(bool throwOnError)
		{
			return null;
		}

		public string GetSQLCondition2(string pattern)
		{
			Regex r;
			r = new Regex("^\\d{1,9}$", RegexOptions.IgnoreCase);
			int id = (r.IsMatch(Value) ? int.Parse(Value) : 0);

			var start =
				$"{Environment.NewLine}" +
				$"NOT EXISTS{Environment.NewLine}" +
				$"(SELECT * FROM Документы.dbo.vwИзображенияДокументов TI{Environment.NewLine}" +
				$"WHERE{Environment.NewLine}" +
				$"TI.КодДокумента = T0.КодДокумента{Environment.NewLine}" +
				$"AND{Environment.NewLine}" +
				$"{pattern}";//TI.КодХранилища

			var res =
				id == 0 ?
				$"{start} <> 0)" :
				$"{start} = {id})";

			return res;
		}

		public override string GetShortText()
		{
			if(Value.Length == 0)
				return shortTextPrefix + textItemPrefix + emptyValueText + textItemPostfix + shortTextPostfix;
			return base.GetShortText();
		}

		public static string GetName(int id)
		{
			string ret;
			using(SqlCommand cm = new SqlCommand("SELECT Хранилище FROM Документы.dbo.Хранилища WHERE КодХранилища = @id"))
			using(cm.Connection = new SqlConnection(Settings.DS_document))
			{
				cm.Parameters.AddWithValue("@id", id);
				try
				{
					cm.Connection.Open();
					ret = (string)cm.ExecuteScalar();
					if(ret.Length == 0)
						ret = "#" + id;
				}
				catch(SqlException sex)
				{
					ret = "#" + id;
					Env.WriteSqlToLog(sex, cm);
				}
				catch(Exception ex)
				{
					ret = "#" + id;
					Env.WriteToLog(ex);
				}
				finally
				{
					if(cm.Connection.State != ConnectionState.Closed)
						cm.Connection.Close();
				}
			}
			return ret;
		}
	}
}