using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Win.Data.DALC.Corporate;

namespace Kesco.Lib.Win.Data.DALC.Directory
{
	/// <summary>
	/// DAL-компонент для доступа к таблице Справочники.dbo.vwЛица
	/// </summary>
	public class PersonDALC : DALC
	{
		#region fields
		private const string typeField = "ТипЛица";
		private const string currentPersonTable = "Справочники.dbo.vwЛицаХолдингаСотрудника";
		private const string orgCardTable = "Справочники.dbo.vwКарточкиЮрЛиц";
		private const string persCardTable = "Справочники.dbo.vwКарточкиФизЛиц";
		private const string orgCardNameRusField = "КраткоеНазваниеРус";
		private const string orgCardNameEngField = "КраткоеНазваниеЛат";
		private const string persLastNameRusField = "ФамилияРус";
		private const string persLastNameEngField = "ФамилияЛат";
		private const string persFirstNameRusField = "ИмяРус";
		private const string persFirstNameEngField = "ИмяЛат";
		private const string persMiddleNameRusField = "ОтчествоРус";
		private const string persMiddleNameEngField = "ОтчествоЛат";
		private const string fromFieldName = "От";
		private const string toFieldName = "До";
		private const string notExistsField = "NOTEXISTS";
		private const string personEmployeeView = "Справочники.dbo.vwЛица_Сотрудники";
		private const string personViewName = "Справочники.dbo.vwЛицаХолдингаАктуальные";
		private const string spFindPerson = "Справочники.dbo.sp_Лица_Поиск";
		private const string fnPersonPermition = "Справочники.dbo.fn_Лица_УровеньДоступа";
		private const string nameRLField = "КличкаRL";
		private const string innField = "ИНН";
		private const string bikField = "БИК";
		private const string kcField = "КорСчет";
		private const string projectField = "КодБизнесПроекта";
		private const string areaField = "КодТерритории";
		private readonly static string employeeTable = EmployeeDALC.TableName0Full;
		private readonly static string employeeIDField = EmployeeDALC.IdField0;
		private readonly static string employeeField = EmployeeDALC.NameField0;
		private int personType = -1;
		public const int AREA_CODE_RUSSIAN_FEDERATION = 188;

		#region contacts
		private static string fnЛицаВнешниеEmail = "Справочники.dbo.fn_ЛицаВнешниеEmail";
		private static string vwКонтакты = "Справочники.dbo.vwКонтакты";
		public static string ContactIDField => "КодКонтакта";
		public static string PersonIDField => "КодЛицаПолучателя";
		public static string PersonNameField => "НазваниеЛицаПолучателя";
		public static string SubordinatePersonIdField => "КодЛицаПолучателяПодчинённого";
		public static string SubordinatePersonNameField => "НазваниеЛицаПолучателяПодчинённого";
		public static string SubordinateDescriptionField => "ОписаниеПодчинения";
		public static string RecieverField => "Получатель";
		public static string EmailField => "EmailПолучателя";
		public static string ChangeTimeField => "Изменено";
		#endregion
		#endregion

		public PersonDALC(string connectionString) : base(connectionString)
		{
			tableName = "Справочники.dbo.vwЛица";
			idField = "КодЛица";
			nameField = "Кличка";
		}

		#region Accessors
		public string OrgCardNameRusField => orgCardNameRusField;
		public string NameRLField => nameRLField;
		public string INNField => innField;
		public string BIKField => bikField;
		public string KCField => kcField;
		public string ProjectField => projectField;
		public string PersonViewName => personViewName;

		/// <summary>
		/// Доступ к полю индификатора территории
		/// </summary>
		public string AreaField => areaField;
		public int PersonType => personType;
		public string OrgCardTable => orgCardTable;
		public string PersCardTable => persCardTable;
		public string FromFieldName => fromFieldName;
		public string ToFieldName => toFieldName;
		#endregion

		#region Get Data
		public DataTable FindPersons(string searchText, bool forSend)
		{
			return FindPersons(searchText, 5, true, forSend);
		}

		public DataTable FindPersons(string searchText, int searchType, bool force, bool forSend)
		{
			return GetDataTable(
				spFindPerson,
			delegate (SqlCommand cmd)
			{
				cmd.CommandType = CommandType.StoredProcedure;

				AddParam(cmd, "@Search", SqlDbType.NVarChar, searchText);
				AddParam(cmd, "@PersonWhereSearch", SqlDbType.Int, searchType);
				AddParam(cmd, "@PersonValidAt", SqlDbType.DateTime, DateTime.Today);
				AddParam(cmd, "@PersonForSend", SqlDbType.Int, forSend ? 1 : 0);
				if (force)
				{
					AddParam(cmd, "@PersonSelectTop", SqlDbType.Int, 11);
				}
				else
				{
					AddParam(cmd, "@PersonEmployee", SqlDbType.Int, -2);
				}
			});
		}

		public DataTable GetPersons(int personType)
		{
			return GetDataTable("SELECT " + tableName + "." + idField + ", " + tableName + "." + nameField + ", " + "ISNULL(" + orgCardTable + "." + orgCardNameRusField + ", " + tableName + "." + nameField + ") " + orgCardNameRusField + " FROM " + tableName + " (nolock) " + " LEFT JOIN " + orgCardTable + " (nolock) ON " + orgCardTable + "." + idField + " = " + tableName + "." + idField + " WHERE " + typeField + " = @Type" + " ORDER BY " + nameField,
				 delegate (SqlCommand cmd)
				 {
					 AddParam(cmd, "@Type", SqlDbType.Int, personType);
				 });
		}

		public string GetPerson(int id)
		{
			object obj = GetField(nameField, id);
			if ((obj is string))
				return (string)obj;

			throw new Exception("Не найдено лицо с кодом " + id);
		}

		/// <summary>
		/// Возврат лица 
		/// (необходимо переделать
		/// </summary>
		/// <param name="id">код лица</param>
		/// <returns>строка полного описания лица</returns>
		public string GetFullPerson(int id)
		{
			string retString = GetRecord<string>("SELECT TOP 1 " + tableName + "." + idField + ", " +
				typeField + ", " +
				nameField + ", " +
				persLastNameRusField + ", " +
				persFirstNameRusField + ", " +
				persMiddleNameRusField + ", " +
				persLastNameEngField + ", " +
				persFirstNameEngField + ", " +
				persMiddleNameEngField + ", " +
				orgCardNameRusField + ", " +
				orgCardNameEngField + ", " +
				"CASE WHEN " + persCardTable + "." + fromFieldName + " < GETDATE() AND " + persCardTable + "." + toFieldName + " > GETDATE() THEN 0 " +
				"ELSE CASE WHEN " + orgCardTable + "." + fromFieldName + " < GETDATE() AND " + orgCardTable + "." + toFieldName + " > GETDATE() THEN 0 ELSE 1 END END " + notExistsField + " " +
				"FROM " + tableName + " (nolock) LEFT OUTER JOIN " + persCardTable + " (nolock) " +
				" ON " + tableName + "." + idField + " = " + persCardTable + "." + idField +
				" LEFT OUTER JOIN " + orgCardTable + " (nolock)" +
				" ON " + tableName + "." + idField + " = " + orgCardTable + "." + idField +
				" WHERE " + tableName + "." + idField + " = @PersonID " +
				"ORDER BY CASE WHEN " + persCardTable + "." + fromFieldName + " < GETDATE() AND " + persCardTable + "." + toFieldName + " > GETDATE() THEN 0 " +
				"ELSE CASE WHEN " + orgCardTable + "." + fromFieldName + " < GETDATE() AND " + orgCardTable + "." + toFieldName + " > GETDATE() THEN 0 ELSE 1 END END",
				delegate (SqlCommand cmd)
				{
					AddParam(cmd, "@PersonID", SqlDbType.Int, id);
				},
				delegate (IDataRecord dr)
				{
					personType = Convert.ToInt32(dr[typeField]);
					if (dr[notExistsField].Equals(0))
					{
						if (dr[typeField].Equals((byte)1))
						{
							if (dr[orgCardNameRusField].ToString().Length > 0)
								retString = dr[orgCardNameRusField].ToString();
							else if (dr[orgCardNameEngField].ToString().Length > 0)
								retString = dr[orgCardNameEngField].ToString();
							else
								retString = dr[nameField].ToString();
						}
						else
						{
							if ((dr[persLastNameRusField].ToString().Length > 0) || (dr[persFirstNameRusField].ToString().Length > 0) || (dr[persMiddleNameRusField].ToString().Length > 0))
							{
								retString = dr[persLastNameRusField].ToString();
								retString += ((retString.Length > 0) ? " " : "") + dr[persFirstNameRusField];
								retString += ((retString.Length > 0) ? " " : "") + dr[persMiddleNameRusField];
							}
							else if ((dr[persLastNameEngField].ToString().Length > 0) || (dr[persFirstNameEngField].ToString().Length > 0) || (dr[persMiddleNameEngField].ToString().Length > 0))
							{
								retString = dr[persLastNameEngField].ToString();
								retString += ((retString.Length > 0) ? " " : "") + dr[persFirstNameEngField];
								retString += ((retString.Length > 0) ? " " : "") + dr[persMiddleNameEngField];
							}
							else
							{
								retString = dr[nameField].ToString();
							}
						}
					}
					else
					{
						retString = dr[nameField] + " (Реквизиты лица не действительны)";
					}
					return retString;
				});

			if (string.IsNullOrEmpty(retString))
				throw new Exception("Не найдено лицо с кодом " + id);
			return retString;
		}

		public DataTable GetPersonEmployees(int personID)
		{
			return GetDataTable("SELECT " +
					employeeTable + "." + employeeIDField + ", " +
					employeeTable + "." + employeeField +
					" FROM " + personEmployeeView + " (nolock) " +
					" INNER JOIN " + employeeTable + " (nolock)" +
					" ON " + employeeTable + "." + employeeIDField + " = " + personEmployeeView + "." + employeeIDField +
					" WHERE " + personEmployeeView + "." + idField + " = @PersonID",
				   delegate (SqlCommand cmd)
				   {
					   AddParam(cmd, "@PersonID", SqlDbType.Int, personID);
				   });
		}

		public DataTable GetCurrentPersons()
		{
			return GetDataTable("SELECT " +
					 currentPersonTable + "." + idField + ", " +
					 currentPersonTable + "." + nameField +
					 " FROM " + currentPersonTable + " (nolock)" + " ORDER BY " + nameField, null);

		}

		public bool CanAddContact(int personID)
		{
			object obj = GetField("select " + fnPersonPermition + "(@PersonID) " + countField,
				countField,
				delegate (SqlCommand cmd)
				{
					AddParam(cmd, "@PersonID", SqlDbType.Int, personID);
				});
			if (obj is int)
				return ((int)obj >= 1);
			try
			{
				return Convert.ToInt32(obj) >= 1;
			}
			catch
			{
				return false;
			}
		}

		public DataTable GetContacts(int personID)
		{
			var query = $"SELECT * FROM {fnЛицаВнешниеEmail}(@ID) ";
			void addParams(SqlCommand cmd) => AddParam(cmd, "@ID", SqlDbType.Int, personID);

			return GetDataTable(query, addParams);
		}

		public DataRow GetContact(int contactID)
		{
			var query0 = $"SELECT {idField} FROM {vwКонтакты} WHERE {ContactIDField} = @ContactID";

			void addParams0(SqlCommand cmd)
			{
				AddParam(cmd, "@ContactID", SqlDbType.Int, contactID);
			};

			var personID = (int)GetFirstRow(query0, addParams0)[idField];

			var query = $"SELECT * FROM {fnЛицаВнешниеEmail}(@ID) WHERE {ContactIDField} = @ContactID";
			
			void addParams(SqlCommand cmd) 
			{
				AddParam(cmd, "@ID", SqlDbType.Int, personID);
				AddParam(cmd, "@ContactID", SqlDbType.Int, contactID);
			};

			return GetFirstRow(query, addParams);
		}
		#endregion

		#region Check Data
		public bool CheckPersons(int[] personIDs)
		{
			if (personIDs.Length == 0)
				return false;

			string personIDstr = "";

			for (int i = 0; i < personIDs.Length; i++)
			{
				personIDstr += ((personIDstr.Length > 0) ? ", " : "");
				personIDstr += personIDs[i].ToString();
			}

			return GetIntField("SELECT TOP 1 " + idField +
				" FROM " + personViewName + " WITH (NOLOCK) WHERE " + idField + " IN (" + personIDstr + ")",
				idField,
				null) > 0;
		}

		// TODO: Реализовать с IDataRecord
		public List<T> CheckPersonsCountry<T>(string personIDs, bool checkin, GetResult del)
		{
			return null;
		}

		public int CheckPersonsCountry(string personIDs, bool checkin)
		{
			return GetIntField("SELECT TOP 1 КодТерритории FROM " + TableName + " (NOLOCK) WHERE КодЛица IN (" + personIDs + ") AND " + AreaField + ((!checkin) ? "=" : "<>") + AREA_CODE_RUSSIAN_FEDERATION, AreaField, null);
		}
		#endregion
	}
}