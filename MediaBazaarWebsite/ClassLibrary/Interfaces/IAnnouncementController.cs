using ClassLibrary.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Interfaces
{
    public interface IAnnouncementController
    {
        private const string CONNECTION_STRING = "Server = mssqlstud.fhict.local; Database = dbi501708_mbazaar; User Id = dbi501708_mbazaar; Password = mediabazaardb;";
        public bool Create(Announcements announcements);
        public bool Update(Announcements announcements);
        public bool Delete(Announcements announcements);
        public Announcements[] GetAll();
        public Announcements[] GetAllCurrent();

		public Announcements GetById(int id);
    }
}
