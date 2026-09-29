using System.Data;
using System.Data.SqlClient;

namespace Kesco.Lib.Win.Data.DALC.Directory
{
	public class FaxRecipientDALC : DALC
	{
		private const string recipientField = "Recipient";
		private const string personIDField = "КодЛица";
		private const string personLinkIDField = "КодСвязиЛиц";
		private const string contactField = "Контакт";
		private const string contactRLField = "КонтактRL";
		private const string contactTypeField = "ТипКонтакта";
		private const string categoryField = "Категория";
		private const string contactTypeCodeField = "КодТипаКонтакта";
		private const string fnКонтактыЛица = "dbo.fn_КонтактыЛицаВнешние";

		public FaxRecipientDALC(string connectionString)
			: base(connectionString)
		{
			tableName = "dbo.vwКонтактыЛица";

			idField = "КодКонтакта";
			nameField = "Кличка";
			descriptionField = "Примечание";
		}

		#region Accessors

		public string RecipientField
		{
			get
			{
				return recipientField;
			}
		}

		public string PersonIDField
		{
			get
			{
				return personIDField;
			}
		}

		public string PersonLinkIDField
		{
			get
			{
				return personLinkIDField;
			}
		}

		public string ContactField
		{
			get
			{
				return contactField;
			}
		}

		public string ContactRLField
		{
			get
			{
				return contactRLField;
			}
		}

		public string ContactTypeField
		{
			get
			{
				return contactTypeField;
			}
		}

		public string ContactTypeCodeField
		{
			get
			{
				return contactTypeCodeField;
			}
		}

		public string CategoryField
		{
			get
			{
				return categoryField;
			}
		}
		#endregion

		#region Get Data
		/// <summary>
		/// все контакты лица, кроме контактов, совпадающих с контактами сотрудников (проверка по домену)
		/// </summary>
		/// <param name="personID"></param>
		/// <returns></returns>
		public DataTable GetPersonRecipientsNotEmployeeContacts0(int personID)
		{
			return GetDataTable(
				$"SELECT * FROM {fnКонтактыЛица}(@ID) ",
				delegate (SqlCommand cmd)
				{
					AddParam(cmd, "@ID", SqlDbType.Int, personID);
				});
		}

		/// <summary>
		/// заглушка, которая возвращает то же, что GetPersonRecipientsNotEmployeeContacts
		/// </summary>
		/// <param name="personID"></param>
		/// <returns></returns>
		public DataTable GetPersonRecipientsAllContacts0(int personID)//
		{
			var query = $"SELECT * FROM {fnКонтактыЛица}(@ID) ";


			return GetDataTable(query,
				delegate (SqlCommand cmd)
				{
					AddParam(cmd, "@ID", SqlDbType.Int, personID);
				});
		}

		public DataRow GetPersonContact(int contactID)
		{
			return GetFirstRow(
				"SELECT TOP 1 " +
				"K." + idField + " " + idField + ", " +
				"K." + contactField + " " + contactField + ", " +
				"K." + personIDField + " " + personIDField + ", " +
				"K." + personLinkIDField + " " + personLinkIDField + ", " +
				"K." + descriptionField + " " + descriptionField + ", " +
				"ТК." + contactTypeField + " " + contactTypeField + ", " +
				"ТК." + categoryField + " " + categoryField + ", " +
				"ТК." + contactTypeCodeField + " " + contactTypeCodeField +
				" FROM " + tableName + " K INNER JOIN " +
				" dbo.ТипыКонтактов ТК ON K.КодТипаКонтакта = ТК.КодТипаКонтакта " +
				" WHERE " + idField + "= @ID",
				delegate (SqlCommand cmd)
				{
					AddParam(cmd, "@ID", SqlDbType.Int, contactID);
				}
			);
		}

		#endregion
	}
}