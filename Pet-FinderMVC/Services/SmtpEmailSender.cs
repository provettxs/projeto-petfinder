using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;

namespace petfinder.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _config;
        private readonly string _host;
        private readonly int _port;
        private readonly string _user;
        private readonly string _pass;
        private readonly string _from;
        private readonly int _timeoutMs;

        public SmtpEmailSender(IConfiguration config)
        {
            _config = config;
            _host = _config["Smtp:Host"] ?? "";
            _port = int.TryParse(_config["Smtp:Port"], out var p) ? p : 587;
            _user = _config["Smtp:User"] ?? "";
            _pass = _config["Smtp:Pass"] ?? "";
            _from = _config["Smtp:From"] ?? _user;
            _timeoutMs = int.TryParse(_config["Smtp:TimeoutMs"], out var t) ? t : 15000;
        }

        public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = true)
        {
            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(_from));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;

            var builder = new BodyBuilder();
            if (isHtml) builder.HtmlBody = body; else builder.TextBody = body;
            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();
            client.Timeout = _timeoutMs;

            var options = _port switch
            {
                465 => SecureSocketOptions.SslOnConnect,
                587 => SecureSocketOptions.StartTls,
                _ => SecureSocketOptions.Auto
            };

            await client.ConnectAsync(_host, _port, options);
            if (!string.IsNullOrEmpty(_user))
                await client.AuthenticateAsync(_user, _pass);

            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}