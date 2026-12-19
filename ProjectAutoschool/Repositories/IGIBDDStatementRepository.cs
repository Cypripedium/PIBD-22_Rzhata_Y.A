using ProjectAutoschool.Entities;
using System.Collections.Generic;

namespace ProjectAutoschool.Repositories
{
    public interface IGIBDDStatementRepository
    {
        IEnumerable<GIBDDStatement> ReadGIBDDStatements();
        void CreateGIBDDStatement(GIBDDStatement statement);
        void DeleteGIBDDStatement(int id);
    }
}