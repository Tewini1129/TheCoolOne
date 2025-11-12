using System;
using System.Collections.Generic;
using System.Text;

namespace TheCoolOne.Migrations
{
    public class PeopleService
    {
        private readonly AppDbContext db;

        public PeopleService()
        {
            db = new AppDbContext();
        }


        public List<Person> GetPeople()
        {
            return db.People.ToList();
        }
    }
}
