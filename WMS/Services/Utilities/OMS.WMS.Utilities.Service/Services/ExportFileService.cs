using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Microsoft.EntityFrameworkCore;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace OMS.WMS.Utilities.Service.Services
{
    public class ExportFileService : IExportFileService
    {

        private string _url = "";
        private string _sFtpUser = "";
        private string _sFtpPass = "";
        private int _sFtpPort;
        private string _path;
        private string _privateKeyPath = "";

        private string _taskUrl = "";

        //Counters
        protected int ErrorCount = 0;
        protected int TotalCount = 0;
        protected int SuccessCount = 0;
        private SftpClient _sftpClient;

        private readonly Data.OMSWMSDbContext _context;

        public ExportFileService(Data.OMSWMSDbContext ctxt)
        {
            _context = ctxt;
        }

        public async Task<bool> ExportFile(string exportPath)
        {

            string? connectionString = _context.Database.GetConnectionString();
            if (connectionString.HasValue() && !string.IsNullOrWhiteSpace(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = new SqlConnection();
                    cmd.CommandTimeout = 0;
                    cmd.Connection.ConnectionString = connectionString;
                    cmd.CommandText = @"
                                IF OBJECT_ID('tempdb..##temp1') IS NOT NULL
	                            BEGIN
		                            DROP TABLE ##temp1
                                    --DROP TABLE ##temp2
	                            END
                                DECLARE @temp TABLE(Hash bigint, compID uniqueidentifier)
                                INSERT INTO @temp
                                EXEC dbo.sp_HashCheck 'vExportData'                        
			                    SELECT DISTINCT compID into ##temp1 from @temp                                
                                exec sp_FileExport";

                    cmd.Connection.Open();
                    XmlReader reader = cmd.ExecuteXmlReader();
                    while (reader.Read())
                    {
                        //XElement testResult = (XElement)XElement.ReadFrom(reader);
                        var xml = reader.ReadOuterXml();
                        if (!string.IsNullOrEmpty(xml))
                        {
                            await File.AppendAllTextAsync(exportPath + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xml", xml.Insert(0, "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<!DOCTYPE Agents PUBLIC \"-//Batch Import//DTD Batch Import Configuration 1.0//EN\" \"wl-batch-import.dtd\">"));                            
                        }
                        else
                            return false;
                    }

                    List<Guid> companiesDone = new List<Guid>();

                    SqlCommand cmdSP = new SqlCommand();
                    cmdSP.Connection = new SqlConnection();
                    cmdSP.CommandTimeout = 0;
                    cmdSP.Connection.ConnectionString = connectionString;// "Password=nrEN2VyCSsKs7ouLrz5UgPY;Persist Security Info=True;User ID=sa;Initial Catalog=PX_OMS_DEV;Data Source=10.141.20.202";

                    cmdSP.CommandText =
                        "SELECT DISTINCT compID FROM ##temp1";
                    if (cmdSP.Connection.State != System.Data.ConnectionState.Open)
                    {
                        cmdSP.Connection.Open();
                    }
                    SqlDataReader sqlDataReader = cmdSP.ExecuteReader();

                    while (sqlDataReader.Read())
                    {
                        Guid company = sqlDataReader.GetGuid(0);
                        SaveCompany(company);

                    }
                    return true;
                }
            }
            return false;
        }

        private bool SaveCompany(Guid company)
        {            
            var query = from a in _context.ExportHistories
                        where a.CompanyId == company
                        select a;

            if (query.Count() > 0)
            {
                var item = query.First();
                item.Modified = DateTime.Now;
                _context.SaveChanges();
            }
            else
            {
                ExportHistory exportHistory = new ExportHistory();
                exportHistory.CompanyId = company;
                exportHistory.Created = DateTime.Now;
                exportHistory.Modified = DateTime.Now;
                exportHistory.CreatedBy = Guid.Empty;
                //exportHistory.Hash = string.Empty;
                _context.ExportHistories.Add(exportHistory);
                _context.SaveChanges();
            }
            return true;
        }

        protected bool OpenConnection()
        {

            if (_sftpClient != null && _sftpClient.IsConnected) 
                return _sftpClient.IsConnected;


            _sftpClient = new SftpClient(_url, _sFtpPort, _sFtpUser, _sFtpPass);

            _sftpClient.Connect();

            return _sftpClient.IsConnected;
        }

        public void SetupSftpClient(string url, string sFtpUser, string sFtpPass, int sFtpPort, string privateKeyPath)
        {
            _url = url;
            _sFtpUser = sFtpUser;
            _sFtpPass = sFtpPass;
            _sFtpPort = sFtpPort;           
        }

        public void UploadFile(string filePath, string sftpUploadPath)
        {
            if (!OpenConnection()) return;

            FileInfo fileInfo = new FileInfo(filePath);

            if (fileInfo.Exists && _sftpClient.IsConnected)
            {
                using (var file = new FileStream(filePath, FileMode.Open))
                {
                    file.Position = 0;

                    //var q = _sftpClient.ListDirectory("");

                    _sftpClient.UploadFile(file, (string.IsNullOrEmpty(sftpUploadPath) ? "/in/" : sftpUploadPath) + fileInfo.Name);

                    file.Close();
                }
            }
            else
                throw new Exception("File does not exist or SFTP not connected");
        }
    }
}
