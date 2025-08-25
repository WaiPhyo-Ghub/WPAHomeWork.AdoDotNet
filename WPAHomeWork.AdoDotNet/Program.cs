using Microsoft.Data.SqlClient;
using System;
using System.Data;
using WPAHomeWork.AdoDotNet;

AdoDotNetService adoDotNetService = new AdoDotNetService();
adoDotNetService.Read();
adoDotNetService.Create();
adoDotNetService.Update();
adoDotNetService.Delete();
