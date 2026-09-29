using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;

namespace Kesco.Lib.Win.Data.DALC.Corporate
{
	/// <summary>
	/// DAL-компонент для доступа к таблице Инвентаризация.dbo.Сотрудники
	/// </summary>
	public class EmployeeDALC : DALC
	{
		private static readonly string tableName0Full = "Инвентаризация.dbo.Сотрудники";
		private static readonly string tableName0 = "Сотрудники";
		private static readonly string idField0 = "КодСотрудника";
		private static readonly string nameField0 = "Сотрудник";

		private static readonly string fioField = "ФИО";
		private static readonly string iofField = "ИОФ";
		private static readonly string fioEngField = "FIO";
		private static readonly string iofEngField = "IOF";
		private static readonly string fField = "Фамилия";
		private static readonly string iField = "Имя";
		private static readonly string oField = "Отчество";
		private static readonly string fEngField = "LastName";
		private static readonly string iEngField = "FirstName";
		private static readonly string oEngField = "MiddleName";
		private static readonly string employeeRuField = "Сотрудник";
		private static readonly string employeeField = "Employee";
		private static readonly string languageField = "Язык";
		private static readonly string emailField = "Email";
		private static readonly string loginField = "Login";
		private static readonly string loginFullField = "LoginFull";
		private static readonly string sidField = "SID";
		private static readonly string accountDisabledField = "AccountDisabled";
		private static readonly string statusField = "Состояние";
		//private static readonly  string fnCurrentRoles = "Инвентаризация.dbo.fn_ТекущиеРоли()";
		//private static readonly  string fnCurrentEmployee = "Инвентаризация.dbo.fn_ТекущийСотрудник()";
		private static readonly string fnCurrentRoles = "fn_ТекущиеРоли()";
		private static readonly string fnCurrentEmployee = "fn_ТекущийСотрудник()";
		private static readonly string changePrimaryEmail = "sp_AD_ChangePrimaryEmail"; //процедура замены основного EMail адреса. не спользовать префикс "Инвентаризация.dbo."!
		private static readonly string roleIDField = "КодРоли";
		private static readonly string currentEmpIDField = "КодСотрудника";
		private static readonly string personIDField = "КодЛица";

		public EmployeeDALC(string connectionString) : base(connectionString)
		{
			tableName = tableName0;
			idField = idField0;
			nameField = nameField0;
		}

		#region Public static properties
		public static string FIOField => fioField;
		public static string IOFField => iofField;
		public static string FIOEngField => fioEngField;
		public static string IOFEngField => iofEngField;
		public static string FField => fField;
		public static string IField => iField;
		public static string FEngField => fEngField;
		public static string IEngField => iEngField;
		public static string OField => oField;
		public static string OEngField => oEngField;
		public static string EmloyeeRuField => employeeRuField;
		public static string EmloyeeField => employeeField;
		public static string LanguageField => languageField;
		public static string LoginField => loginField;
		public static string LoginFullField => loginFullField;
		public static string CurrentEmpIDField => currentEmpIDField;
		public static string AccountDisabledField => accountDisabledField;
		public static string StatusField => statusField;
		public static string SIDField => sidField;
		public static string TableName0 => tableName0;
		public static string TableName0Full => tableName0Full;
		public static string IdField0 => idField0;
		public static string NameField0 => nameField0;
		#endregion

		#region Get Data
		public DataTable GetCompEmployees(bool dismiss)
		{
			return GetDataTable(
				"SELECT " +
					idField + ", " +
					nameField + ", " +
					fioField + ", " +
					fEngField + ", " +
					iEngField + ", " +
					employeeField + ", " +
					fField + "RL " + fField + ", " +
					iField + "RL " + iField + ", " +
					oField + "RL " + oField + ", " +
					loginField +
				" FROM " + tableName +
				" WHERE " + statusField + (dismiss ? " < 5" : (" < 3" +
				" AND " + accountDisabledField + " IS NOT NULL")),
				null);
		}

		public string GetEmployee(int id, bool fullName)
		{
			return (string)GetField(fullName ? nameField : fioField, id);
}

		#region email
		public string GetFioByEmail(string email)
		{
			return (string)GetField(
				$"SELECT {fioField} FROM {tableName} (nolock) WHERE {emailField} = @EMAIL",
				email,
				delegate (SqlCommand cmd)
				{
					AddParam(cmd, "@EMAIL", SqlDbType.VarChar, email);
				});
		}

		public string GetFullNameByEmail(string email)
		{
			var query = $"SELECT {employeeField}, {employeeRuField}, {languageField} FROM {tableName} (nolock) WHERE {emailField} = @EMAIL";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@EMAIL", SqlDbType.VarChar, email);
			}

			var dr = GetFirstRow(query, addParams);

			if (dr is null)
			{
				return null;
			}

			return $"{($"{dr[languageField]}" == "ru" ? dr[employeeRuField] : dr[employeeField])}";
		}

		public string GetEmployeeEng(int id, bool fullName)
		{
			return (string)GetField(fullName ? employeeField : iofEngField, id);
		}

		public string GetEmployeeLanguage(int id)
		{
			return (string)GetField(languageField, id);
		}

		public EmailSubstitutionResult SubstituteEmailAddressAsMain(string newEmailAddress, out string resultEmailAddress)
		{
			var currentUser = GetSystemEmployeeID();
			string currentUserPrimaryEmailAddress = $"{GetField(emailField, currentUser)}";

			if (currentUserPrimaryEmailAddress == newEmailAddress)
			{
				resultEmailAddress = newEmailAddress;
				return EmailSubstitutionResult.EmailsEquals;
			}

			SubstituteByNewEmailAddress(newEmailAddress);

			resultEmailAddress = $"{GetField(emailField, currentUser)}";

			if (resultEmailAddress == newEmailAddress)
			{
				return EmailSubstitutionResult.SuccessSubstitution;
			}
			else
			{
				return EmailSubstitutionResult.FailSubstitution;
			}
		}

		private void SubstituteByNewEmailAddress(string newEmailAddress)
		{
			using (var connection = new SqlConnection(connectionString))
			{
				connection.Open();

				using (var cmd = new SqlCommand(changePrimaryEmail, connection) { CommandType = CommandType.StoredProcedure })
				{
					SqlParameter nameParam = new SqlParameter
					{
						ParameterName = "@Email",
						Value = newEmailAddress,
					};

					cmd.Parameters.Add(nameParam);
					_ = cmd.ExecuteNonQuery();
				}

				connection.Close();
			}
		}

		public enum EmailSubstitutionResult
		{
			CancelSubstitution = 0,
			EmailsEquals = 1,
			SuccessSubstitution = 2,
			FailSubstitution = 3,
		}
		#endregion

		public int GetSystemEmployeeID()
		{
			return GetIntField($"SELECT TOP 1 {idField} FROM {tableName} (nolock) WHERE {sidField} = SUSER_SID()", idField, null);
		}

		public string GetSystemEmployee()
		{
			int curEmpID = GetSystemEmployeeID();

			return curEmpID != 0 ? GetEmployee(curEmpID, false) : null;
		}

		public int[] GetCurrentEmployeeIDs()
		{
			return GetRecords<int>("SELECT DISTINCT " + currentEmpIDField + " FROM " + fnCurrentEmployee, null).ToArray();
		}

		#region IsInRole
		public bool IsInRole(Roles role)
		{
			return IsInRole((int)role, null, false);
		}

		public bool IsInRole(Roles role, string personIDs)
		{
			return IsInRole((int)role, personIDs, true);
		}

		public bool IsInRole(int role, string personIDs, bool check)
		{
			return IsInRole(role, personIDs, check, CancellationToken.None);
		}

		public bool IsInRole(int role, string personIDs, bool check, CancellationToken ct)
		{
			if (!string.IsNullOrEmpty(personIDs) && !personIDs.Trim().StartsWith(","))
			{
				personIDs = $",{personIDs.Replace(" ", "")}";
			}

			var cond1 = 
				personIDs is null ? 
				" = 0" : 
				$" IN (0{personIDs})";

			var cond = 
				check ? 
				$" AND {personIDField}{cond1}" : 
				"";

			var query = 
				$"SELECT TOP 1 {roleIDField} FROM {fnCurrentRoles}{Environment.NewLine}" +
				$"WHERE {roleIDField} = @RuleID {cond}";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@RuleID", SqlDbType.Int, role);
			}

			return GetIntField(query, roleIDField,	addParams , ct) > 0;
		}

		public bool IsSecretary()
		{
			return IsInRole(Roles.FaxSenderWithOutPerson, null);
		}

		public bool IsFaxReceiver()
		{
			return IsInRole(Roles.FaxReceiver);
		}

		public bool IsDocDeleter()
		{
			return IsInRole(Roles.DocDeleter);
		}
		#endregion

		public List<int> GetRoles()
		{
			return GetRecords<int>("SELECT " + roleIDField + " FROM " + fnCurrentRoles, null);
		}

		public List<Roles> GetRolesID()
		{
			return GetRecords<Roles>("SELECT * FROM " + fnCurrentRoles, null,  dr => (Roles)dr[0]);
		}

		/// <summary>
		/// Получение списка Фио сотрудников по кодам упорядоченое по фио
		/// </summary>
		/// <param name="RecipientIDs">коды сотрудников для получения списка</param>
		/// <returns>строка сотрудников</returns>
		public string GetEmployeesFIO(string RecipientIDs)
		{
			return ReadString("SELECT REPLACE(" + fioField + ",' ',CHAR(160)) Получатели FROM " + tableName + " WHERE " + idField + " IN(" + RecipientIDs + ") ORDER BY " + fioField, null).Replace(",", ", ");
		}

		/// <summary>
		/// Получение списка IOF сотрудников по кодам упорядоченое по IOF
		/// </summary>
		/// <param name="RecipientIDs">коды сотрудников для получения списка</param>
		/// <returns>строка сотрудников</returns>
		public string GetEmployeesIOFEn(string RecipientIDs)
		{
			return ReadString("SELECT REPLACE(" + iofEngField + ",' ',CHAR(160)) Получатели FROM " + tableName + " WHERE " + idField + " IN(" + RecipientIDs + ") ORDER BY " + iofEngField, null).Replace(",", ", ");
		}

		/// <summary>
		/// Получение контактов сотрудника
		/// </summary>
		/// <param name="id">Код сотрудника</param>
		/// <returns>Датасет с контактами сотрудника</returns>
		public DataTable GetContacts(int id)
		{
			return GetDataTable("Инвентаризация.dbo.sp_КонтактыСотрудника",
				delegate (SqlCommand cmd)
				{
					cmd.CommandType = CommandType.StoredProcedure;
					AddParam(cmd, "@КодСотрудника", SqlDbType.Int, id);
				});
		}

		public List<Tuple<string, string>> GetEmployeeEmails(int id)
		{
			if (id < 1)
				return null;
			return GetRecords<Tuple<string, string>>("SELECT Email, Описание " +
								" FROM vwEmailСотрудника " +
								" WHERE " + idField + " = @EmpID",
								cmd => AddParam(cmd, "@EmpID", SqlDbType.Int, id),
								dr => new Tuple<string, string>(dr[0].ToString(), dr[1].ToString()));
		}

		public bool IsEmployeeEMail(string mail)
		{
			return false;
		}

		/// <summary>
		/// Email сотрудника
		/// </summary>
		/// <param name="id">код сотрудника</param>
		/// <returns>email или null</returns>
		public string GetEmpEMail(int id)
		{
			return GetField(emailField, id) as string;
		}

		#endregion
	}
}