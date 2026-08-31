using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Network_Analyzer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


		//Ping Button Logic

		private void button1_Click(object sender, EventArgs e) 
		{
			string host = txtPingTarget.Text.Trim();

			if (string.IsNullOrWhiteSpace(host))
			{
				MessageBox.Show("Please enter an IP or domain.");
				return;
			}

			lblPingStatus.Text = "Status : Checking...";
			lblPingTime.Text = "Time : -";
			Application.DoEvents();

			try
			{
				using (var ping = new Ping())
				{
					PingReply reply = ping.Send(host, 2000);

					if (reply.Status == IPStatus.Success)
					{
						lblPingStatus.Text = "Status : Success";
						lblPingTime.Text = $"Time : {reply.RoundtripTime} ms";
					}
					else
					{
						lblPingStatus.Text = $"Status : {reply.Status}";
						lblPingTime.Text = "Time : -";
					}
				}
			}
			catch (Exception ex)
			{
				lblPingStatus.Text = "Status : Error";
				lblPingTime.Text = "Time : -";
				MessageBox.Show(ex.Message, "Ping Error");
			}
		}

        private void lblPingTime_Click(object sender, EventArgs e)
        {

        }




		// Get Network Info Refresh Button

		private void button1_Click_1(object sender, EventArgs e) 
		{
			string localIP = "";
			string macAddress = "";
			string gateway = "";

			// Get active network interface
			var interfaces = NetworkInterface.GetAllNetworkInterfaces()
				.Where(n =>
					n.OperationalStatus == OperationalStatus.Up &&
					n.GetIPProperties().GatewayAddresses.Any() &&
					(n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ||
					 n.NetworkInterfaceType == NetworkInterfaceType.Ethernet));

			foreach (var ni in interfaces)
			{
				// Local IP
				var ipProps = ni.GetIPProperties();

				var ipv4 = ipProps.UnicastAddresses
					.FirstOrDefault(a => a.Address.AddressFamily ==
						System.Net.Sockets.AddressFamily.InterNetwork);

				if (ipv4 != null)
					localIP = ipv4.Address.ToString();

				// MAC
				macAddress = string.Join(":",
					ni.GetPhysicalAddress()
					  .GetAddressBytes()
					  .Select(b => b.ToString("X2")));

				// Gateway
				var gw = ipProps.GatewayAddresses
					.FirstOrDefault(g => g.Address.AddressFamily ==
						System.Net.Sockets.AddressFamily.InterNetwork);

				if (gw != null)
					gateway = gw.Address.ToString();

				break; // first valid adapter enough
			}

			// Update labels
			lblLocalIP.Text = "IP Address : " + localIP;
			lblMac.Text = "MAC Address : " + macAddress;
			lblGateway.Text = "Default Gateway : " + gateway;
		}


		//port scan button Logic

		private void btnScanPorts_Click(object sender, EventArgs e) 
		{
			string ip = textBox1.Text.Trim();   // Target IP textbox

			if (string.IsNullOrWhiteSpace(ip))
			{
				MessageBox.Show("Please enter target IP address.");
				return;
			}

			// Read ports
			if (!int.TryParse(textBox2.Text.Trim(), out int startPort) ||
				!int.TryParse(textBox3.Text.Trim(), out int endPort))
			{
				MessageBox.Show("Please enter valid start and end ports.");
				return;
			}

			if (startPort < 1 || endPort > 65535 || startPort > endPort)
			{
				MessageBox.Show("Port range must be between 1 and 65535, and start <= end.");
				return;
			}

			lstPortResults.Items.Clear();
			lstPortResults.Items.Add("Scanning... (this may take a moment)");
			Application.DoEvents();

			var results = new List<string>();

			for (int port = startPort; port <= endPort; port++)
			{
				bool isOpen = false;

				try
				{
					using (var client = new TcpClient())
					{
						// 150ms timeout per port (small range use)
						var ar = client.BeginConnect(ip, port, null, null);
						isOpen = ar.AsyncWaitHandle.WaitOne(150);

						if (isOpen)
						{
							client.EndConnect(ar);
						}
					}
				}
				catch
				{
					isOpen = false;
				}

				string status = isOpen ? "OPEN" : "CLOSED";
				results.Add($"Port {port} - {status}");
			}

			lstPortResults.Items.Clear();
			foreach (var line in results)
			{
				lstPortResults.Items.Add(line);
			}
		}
	}
}
