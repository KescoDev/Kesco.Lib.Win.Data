using System;
using System.Data.SqlClient;
using System.Data;
using System.Text;

namespace Kesco.Lib.Win.Data.DALC.Documents
{
	public class LogPrintDALC : DALC
	{
		private const string compNameField = "СетевоеИмяКомпьютера";
		private const string docImageIDField = "КодИзображенияДокумента";
		private const string tableEmployeesName = "Инвентаризация.dbo.Сотрудники";
		private const string employeeIDField = "КодСотрудника";

		public LogPrintDALC(string connectionString) : base(connectionString)
		{
			//tableName = "Документы.dbo.logPrint";
			tableName = "logPrint";
			idField = "КодLogPrint";
			nameField = "Принтер";
			editorField = "КодСотрудника";
			editedField = "ВремяПечати";
			descriptionField = "ПричинаПечати";
		}

		#region Accessors
		/// <summaryВремяПечати
		///  поле Сетевое Имя Компьютера
		/// </summary>
		public string CompNameField => compNameField;

		/// <summary>
		/// поле Кода Изображения Документа
		/// </summary>
		public string DocImageIDField => docImageIDField;
		#endregion

		#region Change Data
		/// <summary>
		/// функция для записи одного значения в базу
		/// </summary>
		/// <param name="docImageID"></param>
		/// <param name="compName"></param>
		/// <param name="printed"></param>
		/// <param name="reason"></param>
		/// <returns></returns>
		public int Log(int docImageID, string compName, string printed, string reason)
		{
			if (docImageID <= 0)
			{
				return -1;
			}

			var query = 
				$"INSERT INTO {tableName}{Environment.NewLine}" +
				$"({docImageIDField}, {compNameField}, {nameField}, {descriptionField}){Environment.NewLine}" +
				$"VALUES (@ImageID, @CompName, @Path, @Reason){Environment.NewLine}" +
				$"SELECT SCOPE_IDENTITY() AS {idField}";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@ImageID", SqlDbType.Int, docImageID);
				AddParam(cmd, "@CompName", SqlDbType.NVarChar, compName);
				AddParam(cmd, "@Path", SqlDbType.NVarChar, printed);
				AddParam(cmd, "@Reason", SqlDbType.NVarChar, reason??"");
			}

			var i = GetField(query, idField, addParams);

			if (!(i is null))
			{
				return Convert.ToInt32(i);
			}

			return -1;
		}

		public bool Log(int[] docImageIDs, string compName, string path, string reason)
		{
			var queryBuilder = new StringBuilder();

			for (int i = 0; i < docImageIDs.Length; i++)
			{
				var t =
					$"INSERT INTO {tableName}{Environment.NewLine}" +
					$"({docImageIDField}, {compNameField}, {nameField}){Environment.NewLine}" +
					$"VALUES (@ImageID{i}, @CompName, @Path, @Reason) ";

				if (docImageIDs[i] > 0)
				{
					queryBuilder.AppendLine(t);
				}
			}

			if (queryBuilder.Length == 0)
			{
				return false;
			}

			var query = queryBuilder.ToString().TrimEnd(',');

			void addParams(SqlCommand cmd)
			{
				for (int i = 0; i < docImageIDs.Length; i++)
				{
					AddParam(cmd, $"@ImageID{i}", SqlDbType.Int, docImageIDs[i]);
				}

				AddParam(cmd, "@CompName", SqlDbType.NVarChar, compName);
				AddParam(cmd, "@Path", SqlDbType.NVarChar, path);
				AddParam(cmd, "@Reason", SqlDbType.NVarChar, reason??"");
			}

			var res = Exec(query, addParams);

			return res;
		}

		public bool Update(int basicDocImageID, int insertDocImageID)
		{
			var query = 
				$" INSERT INTO {tableName}{Environment.NewLine}" +
				$"({docImageIDField}, {compNameField}, {nameField}, {editorField}, {editedField}){Environment.NewLine}" +
				$"SELECT @ImageID, {compNameField}, {nameField}, {editorField}, {editedField}{Environment.NewLine}" +
				$"FROM {tableName}{Environment.NewLine}" +
				$"WHERE {docImageIDField} = @BasicImageID";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@ImageID", SqlDbType.Int, insertDocImageID);
				AddParam(cmd, "@BasicImageID", SqlDbType.Int, basicDocImageID);
			}

			var res = Exec(query, addParams);

			return res;
		}

		/// <summary>
		/// Получение данных об выгрузке изображения на диск
		/// </summary>
		/// <param name="imageID">Код изображения документа</param>
		/// <returns>таблица с данными о выгрузках</returns>
		public DataTable GetLogForImage(int imageID)
		{
			var query = 
				$"SELECT {idField}, {nameField}, {descriptionField}, {editedField}, ФИО, IOF, {compNameField}{Environment.NewLine}" +
				$"FROM {tableName} INNER JOIN {tableEmployeesName} AS ts{Environment.NewLine}" +
				$"ON {tableName}.{editorField} = ts.{employeeIDField}{Environment.NewLine}" +
				$"WHERE {docImageIDField} = @ImageID{Environment.NewLine}" +
				$"ORDER BY {editedField} DESC";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@ImageID", SqlDbType.Int, imageID);
			}

			var res = GetDataTable(query, addParams);

			return res;
		}
		#endregion
	}
}