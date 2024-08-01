using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver.Core.Configuration;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using ZstdSharp.Unsafe;

namespace OMS.WMS.Utilities.Service.Services
{
    public class ExportFileService : IExportFileService
    {                                               
        private string _privateKeyPath = "";    
        private string _connectionString;                
        private bool UpdateRecord;
        private string _fileName;
        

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

        public async Task<bool> ExportFile(string _exportPath, string _executionTime, string _SFTPHost, string _SFTPUser, string _SFTPP, string _SFTPPath, bool _ExecuteOnStart, string _LogPath, string _LogFile, int _port, bool _EnableLogging, Guid modifiedBy, bool UseSFTP, string RIDs = null)
        {
            Logging.LogFile = _LogFile;
            Logging.EnableLogging = _EnableLogging;
            Logging.LogPath = _LogPath;

            Logging.LogMessage("Startng the export method");            
            _connectionString = _context.Database.GetConnectionString();
            
            using (SqlDataAdapter adapter = new SqlDataAdapter())
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = new SqlConnection();
                cmd.CommandTimeout = 0;
                cmd.Connection.ConnectionString = _connectionString;
                cmd.CommandText = @"
                                     IF OBJECT_ID('tempdb..##temp1') IS NOT NULL	                            
	                                    DROP TABLE ##temp1
										                            
                                     IF Object_id('tempdb..#ViewTable') IS NOT NULL
	                                    DROP Table #ViewTable
    
                                     SELECT * into #ViewTable FROM vExportData 
                                   ";

                if (!string.IsNullOrEmpty(RIDs))
                {
                    cmd.CommandText += " WHERE RetailerId in ('" + RIDs +"')";
                    cmd.CommandText += @"DECLARE @temp TABLE(Hash bigint, compID uniqueidentifier)
                                INSERT INTO @temp
                                EXEC dbo.sp_HashCheck '#ViewTable'
								SELECT DISTINCT compID into ##temp1 from @temp
                                        exec sp_FileExport " + "'" + RIDs + "'";
                }
                else
                {
                    cmd.CommandText += @"DECLARE @temp TABLE(Hash bigint, compID uniqueidentifier)
                                INSERT INTO @temp
                                EXEC dbo.sp_HashCheck '#ViewTable'
								SELECT DISTINCT compID into ##temp1 from @temp
                                        exec sp_FileExport ";
                }

                    //cmd.CommandText = @"
                    //            IF OBJECT_ID('tempdb..##temp1') IS NOT NULL
	                   //         BEGIN
		                  //          DROP TABLE ##temp1                                    
	                   //         END
                    //            DECLARE @temp TABLE(Hash bigint, compID uniqueidentifier)
                    //            INSERT INTO @temp
                    //            EXEC dbo.sp_HashCheck 'vExportData'                        
			                 //   SELECT DISTINCT compID into ##temp1 from @temp                                
                    //            exec sp_FileExport ";

                //if(!string.IsNullOrEmpty(RIDs))
                //{
                //    cmd.CommandText += "'" + RIDs + "'";
                //}


                cmd.Connection.Open();
                XmlReader reader = cmd.ExecuteXmlReader();

                while (reader.Read())
                {
                    //XElement testResult = (XElement)XElement.ReadFrom(reader);
                    var xml = reader.ReadOuterXml();
                    if (!string.IsNullOrEmpty(xml))
                    {
                        _fileName = _exportPath + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xml";
                        File.AppendAllText(_fileName, xml.Insert(0, "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<!DOCTYPE Agents PUBLIC \"-//Batch Import//DTD Batch Import Configuration 1.0//EN\" \"wl-batch-import.dtd\">"));

                        if (UseSFTP)
                        {
                            Logging.LogMessage("File created: Filename is " + Path.GetFileName(_fileName));
                            UploadFile(_fileName, _SFTPHost, _SFTPUser, _SFTPP, _SFTPPath, _port);
                        }
                        else
                            File.WriteAllText(_SFTPPath + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xml", File.ReadAllText(_fileName));

                        Logging.LogMessage("Uploading file " + Path.GetFullPath(_fileName));
                        UpdateRecord = true;
                    }
                    else
                    {
                        Logging.LogMessage("Nothing to upload");
                        return false;
                    }
                }

                if (UpdateRecord)
                {
                    List<Guid> companiesDone = new List<Guid>();

                    SqlCommand cmdSP = new SqlCommand();
                    cmdSP.Connection = new SqlConnection();
                    cmdSP.CommandTimeout = 0;
                    cmdSP.Connection.ConnectionString = _connectionString;// "Password=nrEN2VyCSsKs7ouLrz5UgPY;Persist Security Info=True;User ID=sa;Initial Catalog=PX_OMS_DEV;Data Source=10.141.20.202";

                    cmdSP.CommandText =
                        "SELECT DISTINCT a.CompanyId FROM crm.RetailerProfile RP JOIN ##Agent a on RP.RetailerId = a.outlet_id";
                    if (cmdSP.Connection.State != System.Data.ConnectionState.Open)
                    {
                        cmdSP.Connection.Open();
                    }
                    SqlDataReader sqlDataReader = cmdSP.ExecuteReader();

                    while (sqlDataReader.Read())
                    {
                        Guid company = sqlDataReader.GetGuid(0);
                        SaveCompany(company, modifiedBy);
                        companiesDone.Add(company);

                        if (_EnableLogging)
                            Logging.LogMessage("Updated company " + company.ToString());
                    }
                }
            }

            if (!UpdateRecord)
                Logging.LogMessage("Nothing to upload");
            return false;
        }

        private bool SaveCompany(Guid company, Guid modifiedBy)
        {            
            var query = from a in _context.ExportHistories
                        where a.CompanyId == company
                        select a;

            if (query.Count() > 0)
            {
                var item = query.First();
                item.Modified = DateTime.Now;
                item.ModifiedBy = modifiedBy;
                _context.SaveChanges();
            }
            else
            {
                ExportHistory exportHistory = new ExportHistory();
                exportHistory.CompanyId = company;
                exportHistory.Created = DateTime.Now;
                exportHistory.Modified = DateTime.Now;
                exportHistory.CreatedBy = modifiedBy;
                exportHistory.ModifiedBy = modifiedBy;
                //exportHistory.Hash = string.Empty;
                _context.ExportHistories.Add(exportHistory);
                _context.SaveChanges();
            }
            return true;
        }        

        public bool UploadFile(string fileName, string host, string user, string pass, string uploadPath, int port)
        {                              
            //string key = ConfigurationManager.AppSettings["publicKeyFile"].ToString();
            
            using (SftpClient sftpClient = new SftpClient(GetSFTPConnection(host, user, port, pass)))
            {
                Console.WriteLine("Connect to server");
                sftpClient.Connect();
                Console.WriteLine("Creating FileStream object to stream a file");
                string workingDir = sftpClient.WorkingDirectory;
                sftpClient.ChangeDirectory(uploadPath);
                workingDir = sftpClient.WorkingDirectory;
                using (FileStream fs = new FileStream(fileName, FileMode.Open))
                {
                    sftpClient.BufferSize = 1024;
                    sftpClient.UploadFile(fs, Path.GetFileName(fileName));
                }
                sftpClient.Dispose();
                return true;
            }

            return false;
        }

        private ConnectionInfo GetSFTPConnection(string host, string username, int port, string password)
        {
            var connectionInfo = new ConnectionInfo(host, username, new PasswordAuthenticationMethod(username, password));
            return connectionInfo;
        }

        private AuthenticationMethod[] privateKeyObject(string username, string publicKeyPath)
        {
            PrivateKeyFile privateKeyFile = new PrivateKeyFile(publicKeyPath);
            PrivateKeyAuthenticationMethod privateKeyAuthenticationMethod =
               new PrivateKeyAuthenticationMethod(username, privateKeyFile);
            return new AuthenticationMethod[]
            {
            privateKeyAuthenticationMethod
            };
        }        

        public async Task<List<RetailerImportDetailDTO>> GetRetailersUploaded(Guid userId = default(Guid))
        {
            RetailerImportDetailDTO exportDTO = new RetailerImportDetailDTO();
            if (userId == Guid.Empty)
            {

                var query = from a in _context.RetailerProfiles
                            join eh in _context.ExportHistories on a.CompanyId equals eh.CompanyId
                            join c in _context.Companies on a.CompanyId equals c.Id
                            join b in _context.People on eh.ModifiedBy equals b.ids_usr_sub
                            select new RetailerImportDetailDTO
                            {     
                                CompanyId = c.Id,
                                ModifiedBy = b.FirstName + " " + b.Surname,
                                RetailerId =  a.RetailerId,
                                CompanyName = c.CompanyName,
                                ModifiedDate = eh.Modified.HasValue ? eh.Modified.Value : DateTime.MinValue
                            };

                var result = await query.ToListAsync();
                return result;
                //exportDTO.RetailerProfiles = result;                
            }
            else
            {
                var query = from a in _context.RetailerProfiles
                            join eh in _context.ExportHistories on a.CompanyId equals eh.CompanyId
                            join c in _context.Companies on a.CompanyId equals c.Id   
                            join b in _context.People on eh.ModifiedBy equals b.ids_usr_sub
                            where eh.ModifiedBy == userId
                            select new RetailerImportDetailDTO
                            {
                                CompanyId = c.Id,
                                ModifiedBy = b.FirstName + " " + b.Surname,
                                RetailerId = a.RetailerId,
                                CompanyName = c.CompanyName,
                                ModifiedDate = eh.Modified.HasValue ? eh.Modified.Value : DateTime.MinValue
                            };

                var result = await query.ToListAsync();
                return result;
            }            
        }        
    }

    public static class Logging
    {
        public static bool EnableLogging{get;set;}
        public static string LogPath { get;set;}
        public static string LogFile { get;set;}
        public static void LogMessage(string message)
        {
            try
            {
                if (!Directory.Exists(Environment.CurrentDirectory + LogPath))
                    Directory.CreateDirectory(Environment.CurrentDirectory + LogPath);

                if (EnableLogging)
                    File.AppendAllText(Environment.CurrentDirectory + LogPath + LogFile + DateTime.Now.ToString("yyyy-MM-dd") + ".log", "DateTime: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + message + Environment.NewLine);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
