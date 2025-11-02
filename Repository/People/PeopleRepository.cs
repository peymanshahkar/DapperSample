using Dapper;
using DarianTablet.Shared.Dto;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.Repository.People
{


    public interface IPeopleRepository
    {
        Task<List<PeopleDto>> GetAllPeopleSupplement();
    }
    public class PeopleRepository:IPeopleRepository
    {
        private readonly IDbConnection _dbConnection;
        private string sqlconnectionString;
        public PeopleRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
            sqlconnectionString = dbConnection.ConnectionString;
        }
        private IDbConnection GetConnection()
        {
            return new SqlConnection(sqlconnectionString);
        }
        public async Task<List<PeopleDto>> GetAllPeopleSupplement()
        {
            using (var connection = GetConnection())
            {
                var query = @"
                            SELECT 
                                P.PeopleId,
                                ISNULL(P.Title,'')+' '+ISNULL(P.FirstName,'')+' '+ISNULL(P.LastName,'') AS FullName,
                                P.NationalCode,
                                P.Tel,
                                P.[Address]
                            FROM cmn.People P
                                LEFT JOIN cmn.PeoplePeopleType ppt ON ppt.PeopleId=p.PeopleId
                            WHERE ppt.PeopleTypeId IN(2) And P.IsActive=1
                            ORDER BY 1 DESC";


                var result = await connection.QueryAsync<PeopleDto>(query);

                if (result==null)
                    return new List<PeopleDto>();

                return result.ToList();
            }
        }

       


    }
}
