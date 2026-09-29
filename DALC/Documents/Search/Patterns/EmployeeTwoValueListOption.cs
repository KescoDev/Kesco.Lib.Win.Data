using System;
using System.Data.SqlClient;
using System.Resources;
using System.Xml;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns
{
	public class EmployeeTwoValueListOption : TwoListValueOption
	{
		public EmployeeTwoValueListOption(XmlElement el) : base(el)
		{
			var resources = new ResourceManager(typeof(EmployeeTwoValueListOption));

			emptyValueText = resources.GetString("emptyValueText");
			emptyValueText2 = resources.GetString("emptyValueText2");

			textItemPrefix = string.Empty;
			textItemPostfix = string.Empty;

			shortTextPrefix = resources.GetString("shortTextPrefix");
			shortTextPostfix = string.Empty;
			shortTextSplitter = resources.GetString("shortTextSplitter");

			htmlPostfix = string.Empty;
			htmlSplitter = resources.GetString("htmlSplitter");
			htmlSplitter2 = resources.GetString("htmlSplitter2");
		}

		public override string GetItemText(string key)
		{
			string s;
			var resources = new ResourceManager(typeof(EmployeeListOption));

			var cm =
				new SqlCommand("SELECT " + resources.GetString("FIO") +
						" FROM Инвентаризация..Сотрудники WITH(NOLOCK) WHERE КодСотрудника=" + key)
				{
					Connection = new SqlConnection(Settings.DS_document)
				};

			try
			{
				cm.Connection.Open();
				s = (string)cm.ExecuteScalar();
				if (s.Length == 0)
					s = "#" + key;
			}
			catch (SqlException sex)
			{
				Env.WriteSqlToLog(sex, cm);
				s = "#" + key;
			}
			catch (Exception ex)
			{
				Env.WriteToLog(ex);
				s = "#" + key;
			}
			finally
			{
				cm.Connection.Close();
				cm.Dispose();
			}
			return s;
		}

		public virtual string GetSubText()
		{
			return base.GetSubText();
		}
	}
}