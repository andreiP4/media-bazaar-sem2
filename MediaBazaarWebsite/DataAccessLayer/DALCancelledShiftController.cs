using ClassLibrary.Classes;
using ClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
	public class DALCancelledShiftController : ICancelledShiftController
	{
		private const string CONNECTION_STRING = "Server = mssqlstud.fhict.local; Database = dbi501708_mbazaar2; User Id = dbi501708_mbazaar2; Password = mediabazaardb2;";
		public bool Create(CancelledShift cancelledShift)
		{
			throw new NotImplementedException();
		}

		public bool Delete(CancelledShift cancelledShift)
		{
			throw new NotImplementedException();
		}

		public CancelledShift[] GetAll()
		{
			throw new NotImplementedException();
		}

		public CancelledShift[] GetAllAssigned(Employee employee)
		{
			throw new NotImplementedException();
		}

		public CancelledShift GetById(int id)
		{
			throw new NotImplementedException();
		}

		public bool Update(CancelledShift cancelledShift)
		{
			throw new NotImplementedException();
		}
	}
}
