
using EmailSendWebAPP.IInterface;

namespace EmailSendWebAPP.Utility
{
    public class EmailSchedulerService : BackgroundService
    {
        private readonly ILogger<EmailSchedulerService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public EmailSchedulerService(ILogger<EmailSchedulerService> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Email Scheduler Service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = DateTime.Now;
                    var nextRunTime = DateTime.Today.AddHours(23).AddMinutes(23);

                    if (now > nextRunTime)
                        nextRunTime = nextRunTime.AddDays(1); // schedule for next day if already passed

                    var delay = nextRunTime - now;
                    _logger.LogInformation("Next email send scheduled at {time}", nextRunTime);

                    await Task.Delay(delay, stoppingToken);

                    // Execute your email sending logic
                    await SendDailyEmailAsync();

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while executing email schedule.");
                }
            }
        }

        private async Task SendDailyEmailAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
            string body = @"
                <html>
                <head>
                  <style>
                    body {
                      font-family: 'Segoe UI', Arial, sans-serif;
                      background-color: #f4f6f8;
                      padding: 0;
                      margin: 0;
                    }

                    .container {
                      background-color:#f1f1f1;
                      width: 90%;
                      max-width: 900px;
                      margin: 30px auto;
                      border-radius: 12px;
                      box-shadow: 0px 4px 15px rgba(0,0,0,0.1);
                      overflow: hidden;
                    }

                    .header {
                      background-color: #0078D7;
                      color: white;
                      padding: 20px;
                      text-align: center;
                      font-size: 22px;
                      font-weight: bold;
                    }

                    .content {
                      padding: 25px;
                      color: #333;
                    }

                    table {
                      width: 100%;
                      border-collapse: collapse;
                      margin-top: 15px;
                      border-radius: 8px;
                      overflow: hidden;
                    }

                    th {
                      background-color: #0b4819;
                      color: white;
                      padding: 10px;
                      text-align: left;
                      font-size: 14px;
                    }

                    td {
                      border: 1px solid #ddd;
                      padding: 10px;
                      font-size: 14px;
                    }

                    tr:nth-child(even) {
                      background-color: #f9f9f9;
                    }

                    tr:hover {
                      background-color: #f1f1f1;
                    }

                    .footer {
                      background-color: #035711;
                      color: white;
                      text-align: center;
                      padding: 10px;
                      font-size: 12px;
                    }
                  </style>
                </head>

                <body>
                  <div class='container'>
   
                    <div class='content'>
                      <h4>Dear Concern,</p>
                      <p>Please find below today's employee attendance summary:</p>

                      <table>
                        <tr>
                          <th>SL</th>
                          <th>Employee Code</th>
                          <th>Employee Name</th>
                          <th>In Time</th>
                          <th>Remarks / Comments</th>
                        </tr>

                        <tr><td>1</td><td>EMP001</td><td>Robi Ahmed</td><td>09:05 AM</td><td>On Time</td></tr>
                        <tr><td>2</td><td>EMP002</td><td>Nayeem Khan</td><td>09:20 AM</td><td>Late Arrival</td></tr>
                        <tr><td>3</td><td>EMP003</td><td>Tanvir Hasan</td><td>08:55 AM</td><td>Early In</td></tr>
                        <tr><td>4</td><td>EMP004</td><td>Mehedi Rahman</td><td>09:30 AM</td><td>Traffic Delay</td></tr>
                        <tr><td>5</td><td>EMP005</td><td>Farhana Sultana</td><td>09:00 AM</td><td>On Time</td></tr>
                        <tr><td>6</td><td>EMP006</td><td>Rafiul Islam</td><td>09:10 AM</td><td>On Time</td></tr>
                        <tr><td>7</td><td>EMP007</td><td>Sumaiya Akter</td><td>09:25 AM</td><td>Late Arrival</td></tr>
                        <tr><td>8</td><td>EMP008</td><td>Tasnim Chowdhury</td><td>08:50 AM</td><td>Early In</td></tr>
                        <tr><td>9</td><td>EMP009</td><td>Fahim Hossain</td><td>09:15 AM</td><td>On Time</td></tr>
                        <tr><td>10</td><td>EMP010</td><td>Nasir Uddin</td><td>09:05 AM</td><td>On Time</td></tr>
                        <tr><td>11</td><td>EMP011</td><td>Saima Rahman</td><td>09:30 AM</td><td>Late</td></tr>
                        <tr><td>12</td><td>EMP012</td><td>Imran Ali</td><td>08:45 AM</td><td>Early In</td></tr>
                        <tr><td>13</td><td>EMP013</td><td>Jannat Ara</td><td>09:00 AM</td><td>On Time</td></tr>
                        <tr><td>14</td><td>EMP014</td><td>Abdur Rahim</td><td>09:25 AM</td><td>Traffic Issue</td></tr>
                        <tr><td>15</td><td>EMP015</td><td>Mahmudul Hasan</td><td>09:10 AM</td><td>On Time</td></tr>
                        <tr><td>16</td><td>EMP016</td><td>Sadia Jahan</td><td>09:40 AM</td><td>Late</td></tr>
                        <tr><td>17</td><td>EMP017</td><td>Shafiqur Rahman</td><td>09:00 AM</td><td>On Time</td></tr>
                        <tr><td>18</td><td>EMP018</td><td>Rakibul Islam</td><td>08:55 AM</td><td>Early In</td></tr>
                        <tr><td>19</td><td>EMP019</td><td>Rasel Mia</td><td>09:20 AM</td><td>Late Arrival</td></tr>
                        <tr><td>20</td><td>EMP020</td><td>Sharmin Akter</td><td>09:10 AM</td><td>On Time</td></tr>
                        <tr><td>21</td><td>EMP021</td><td>Khalid Mahmud</td><td>09:00 AM</td><td>On Time</td></tr>
                        <tr><td>22</td><td>EMP022</td><td>Al Amin</td><td>08:50 AM</td><td>Early In</td></tr>
                        <tr><td>23</td><td>EMP023</td><td>Rehnuma Islam</td><td>09:15 AM</td><td>On Time</td></tr>
                        <tr><td>24</td><td>EMP024</td><td>Atiqur Rahman</td><td>09:25 AM</td><td>Late Arrival</td></tr>
                        <tr><td>25</td><td>EMP025</td><td>Nusrat Jahan</td><td>09:00 AM</td><td>On Time</td></tr>
                      </table>

                      <p style='margin-top: 20px;'>Thanks and Regards,<br/>HR<br/>If any Query please contact hr@itcbd.com</p>
                    </div>

                    <div class='footer'>
                       This report has been automatically generated by the HRIS System — IT Consultants PLC.
                    </div>
                  </div>
                </body>
                </html>
                ";
              await emailService.SendEmailAsync("robi@itcbd.com", "Daily Attendace Report", body);
            _logger.LogInformation("Daily email sent successfully at {time}", DateTime.Now);
        }
    }
}
