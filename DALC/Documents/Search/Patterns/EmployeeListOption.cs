using System;
using System.Data.SqlClient;
using System.Resources;
using System.Xml;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns
{
	public class EmployeeListOption : ListOption
	{
		public EmployeeListOption(XmlElement el) : base(el)
		{
			var resources = new ResourceManager(typeof(EmployeeListOption));
			emptyValueText = resources.GetString("emptyValueText");
			textItemPrefix = string.Empty;
			textItemPostfix = string.Empty;
			shortTextPostfix = string.Empty;
			htmlPostfix = string.Empty;
		}

		public override string GetItemText(string key)
		{
			string s = null;
			System.Resources.ResourceManager resources = new System.Resources.ResourceManager(typeof(EmployeeListOption));
			using (SqlCommand cm = new SqlCommand("SELECT " + resources.GetString("FIO") + " FROM Инвентаризация..Сотрудники WHERE КодСотрудника=" + key))
			using (cm.Connection = new SqlConnection(Settings.DS_document))
			{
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
				}
				catch (Exception ex)
				{
					Env.WriteToLog(ex);
					s = "#" + key;
				}
				finally
				{
					cm.Connection.Close();
				}
			}
			return s;
		}

		public virtual string GetSubText()
		{
			return string.IsNullOrEmpty(Value) ? emptyValueText : base.GetShortText();
		}
	}
}