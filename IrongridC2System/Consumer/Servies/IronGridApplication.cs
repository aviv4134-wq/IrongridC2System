using Consumer.Enums;
using Microsoft.EntityFrameworkCore;
using Producer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static Confluent.Kafka.ConfigPropertyNames;
using static System.Formats.Asn1.AsnWriter;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Consumer.Servies
{


        public class IronSqlServies 
    {
        private IronGridApplication _context;


        public IronSqlServies(IronGridApplication context)
        {

            _context = context;
        }


        public async Task ProcessUav(string uavReport)
        {
           Report reportUavSerilyzed  =  JsonSerializer.Deserialize<Report>(uavReport)!;
            var reportExist = await _context.Assetlivestatuses.FirstOrDefaultAsync(a => a.AssetId == reportUavSerilyzed.AssetId);
            if (reportExist == null)
            {
                bool isVerfid = true;
                string processedStatus = statusProccessCalculator(reportUavSerilyzed.RawValue);
                if (processedStatus == "Warning19")
                {
                    processedStatus = "Warning";
                    
                }
                else if (processedStatus == "Warning") isVerfid = false;

                


                var asstesLive = new AssetLiveStatus
                {
                    AssetId = reportUavSerilyzed.AssetId,
                    AssetType = reportUavSerilyzed.AssetType,
                    RawValue = reportUavSerilyzed.RawValue,
                    LastUpdate = reportUavSerilyzed.Timestamp,
                    ProcessedStatus = processedStatus,
                    IsVerified = isVerfid
                };

                await _context.Assetlivestatuses.AddAsync(asstesLive);
            }
            
            else
            {
                bool isVerfid = true;
                string processedStatus = statusProccessCalculator(reportExist.RawValue);
                if (processedStatus == "Warning19")
                {
                    processedStatus = "Warning";

                }
                else if (processedStatus == "Warning") isVerfid = false;

                reportExist.AssetId = reportUavSerilyzed.AssetId;
                reportExist.AssetType = reportUavSerilyzed.AssetType;
                reportExist.RawValue = reportUavSerilyzed.RawValue;
                reportExist.LastUpdate = reportUavSerilyzed.Timestamp;
                reportExist.IsVerified = isVerfid;
                reportExist.ProcessedStatus = processedStatus;

            }
            
            await _context.SaveChangesAsync();

        }


        public string? statusProccessCalculator(string rawValue)
        {
            string processedStatus = "";
            bool isnumber = int.TryParse(rawValue, out int buttery);


            if (isnumber == false) processedStatus = "Warning";


            else if (buttery >= 20 && buttery <= 100)
            {
                processedStatus = "Stable";

            }
            else if (buttery >= 0 && buttery <= 19)
                processedStatus = "Warning19";

            else processedStatus = "Warning";


            return processedStatus;

        }


        public async Task ProcessSensors(string perimeterSensor)
        {
            Report sensorReportSerilyzed = JsonSerializer.Deserialize<Report>(perimeterSensor)!;
            var reportExist = await _context.Assetlivestatuses.FirstOrDefaultAsync(a => a.AssetId == sensorReportSerilyzed.AssetId);
            if (reportExist == null)
            {
                bool isverfid = true;

                string status = "Warning";

                if (Enum.TryParse(sensorReportSerilyzed.RawValue, true, out goodSensor goodstatus) || sensorReportSerilyzed.RawValue == "gud")
                    status = "Stable";

                else if (Enum.TryParse(sensorReportSerilyzed.RawValue, true, out Badsensor badstatus) || sensorReportSerilyzed.RawValue == "bad")
                    status = "Warning";

                else isverfid = false;


                var SensorReport = new AssetLiveStatus
                {
                    AssetId = sensorReportSerilyzed.AssetId,
                    AssetType = sensorReportSerilyzed.AssetType,
                    ProcessedStatus = status,
                    IsVerified = isverfid,
                    LastUpdate = sensorReportSerilyzed.Timestamp,
                    RawValue = sensorReportSerilyzed.RawValue
                };

                await _context.Assetlivestatuses.AddAsync(SensorReport);
            }

            else
            {
                bool isVerfid = true;


                string status = "Warning";

                if (Enum.TryParse(sensorReportSerilyzed.RawValue, true, out goodSensor goodstatus) || sensorReportSerilyzed.RawValue == "gud")
                    status = "Stable";

                else if (Enum.TryParse(sensorReportSerilyzed.RawValue, true, out Badsensor badstatus) || sensorReportSerilyzed.RawValue == "bad")
                    status = "Warning";

                else isVerfid = false;

                reportExist.AssetId = sensorReportSerilyzed.AssetId;
                reportExist.AssetType = sensorReportSerilyzed.AssetType;
                reportExist.RawValue = sensorReportSerilyzed.RawValue;
                reportExist.LastUpdate = sensorReportSerilyzed.Timestamp;
                reportExist.IsVerified = isVerfid;
                reportExist.ProcessedStatus = status;

            }

                await _context.SaveChangesAsync();





            }

        }




    }

