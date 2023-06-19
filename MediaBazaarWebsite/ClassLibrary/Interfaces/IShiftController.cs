using ClassLibrary.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Interfaces
{
	public interface IShiftController
	{
		private const string CONNECTION_STRING = "Server = mssqlstud.fhict.local; Database = dbi501708_mbazaar; User Id = dbi501708_mbazaar; Password = mediabazaardb;";

		public bool Create(Shift shift);
		public bool Update(Shift shift);
		public bool Delete(Shift shift);
		public Shift[] GetAll();
		public Shift[] GetAllAssigned(Employee employee);
		public Shift[] GetAllByDate(DateTime date);
		public Shift GetById(int id);
		public Shift[] GetFutureShiftsByEmp(Employee employee);
		public Shift[] GetShiftsFromVacation(Vacation vacation);

    }
}
