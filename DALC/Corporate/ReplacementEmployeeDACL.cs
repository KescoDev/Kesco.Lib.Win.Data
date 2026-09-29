using System.Collections.Generic;
using Kesco.Lib.Win.Data.Temp.Objects;

namespace Kesco.Lib.Win.Data.DALC.Corporate
{
	public class ReplacementEmployeeDALС : DALC
	{
		private const string GET_LEST_QUERY =
@"SELECT DISTINCT СЗА.КодСотрудника, СЗА.Сотрудник, СЗА.ФИО, СЗА.Employee, СЗА.FIO
FROM Инвентаризация.dbo.fn_ТекущийСотрудник() ЗС INNER JOIN
Инвентаризация.dbo.Сотрудники СЗА ON СЗА.КодСотрудника = ЗС.КодСотрудника";

		private string connectionStringUser;

		public ReplacementEmployeeDALС(string connectionString, string connectionStringUser) : base(connectionString)
		{
			this.connectionStringUser = connectionStringUser;
		}

		public List<Employee> GetReplacementEmployees()//Objects.Employee employee
		{
			return GetRecords<Employee>(GET_LEST_QUERY,
				//cmd => cmd.Parameters.AddWithValue("@КодСотрудника", employee.ID),
				null,
				reader =>
				{
					int empID = (int)reader[EmployeeDALC.IdField0];
					string fullName = (string)reader[EmployeeDALC.EmloyeeRuField];
					string shortName = (string)reader[EmployeeDALC.FIOField];
					string fullNameEn = (string)reader[EmployeeDALC.EmloyeeField];
					string shortNameEn = (string)reader[EmployeeDALC.FIOEngField];

					Employee emp = new Employee(empID, shortName, fullName, shortNameEn, fullNameEn, DALC.empDALC);
					return emp;
				});
		}
	}
}