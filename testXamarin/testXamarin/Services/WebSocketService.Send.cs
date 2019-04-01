using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using Newtonsoft.Json;
using testXamarin.Models;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace testXamarin.Services
{
    public partial class WebSocketService : IWebSocketService
    {
        private void SendPacket(Models.Packet item)
        {
            if (credentialsChecked && !string.IsNullOrEmpty(username))
            {
                var msg = new WSMessage
                {
                    MessagDateTime = DateTime.Now,
                    Type = WSMessageType.Packet,
                    Text = JsonConvert.SerializeObject(item),
                    UserId = username
                };

                string serialisedMessage = JsonConvert.SerializeObject(msg);
                logger.Debug("send packet");
                SendMessageAsync(serialisedMessage);
            }
            else
            {
				//show an error
				logger.Debug("WebSocketService.Send - Missing Username or Credentials.");
			}
        }

        public void SendCollarGPS(GPSPoint item)
        {
            if (credentialsChecked && !string.IsNullOrEmpty(username))
            {
                var msg = new WSMessage
                {
                    MessagDateTime = DateTime.Now,
                    Type = WSMessageType.TrackingInfo,
                    Text = JsonConvert.SerializeObject(item),
                    UserId = username
                };

                string serialisedMessage = JsonConvert.SerializeObject(msg);
                logger.Debug("send gps point");
                SendMessageAsync(serialisedMessage);
            }
            else
            {
				//show an error
				logger.Debug("WebSocketService.Send - Missing Username or Credentials.");
			}
        }

        private void SendCollarStatus(CollarStatus item)
        {
            if (credentialsChecked && !string.IsNullOrEmpty(username))
            {
                var msg = new WSMessage
                {
                    MessagDateTime = DateTime.Now,
                    Type = WSMessageType.CollarStatus,
                    Text = JsonConvert.SerializeObject(item),
                    UserId = username
                };

                string serialisedMessage = JsonConvert.SerializeObject(msg);
                logger.Debug("send collar status");
                SendMessageAsync(serialisedMessage);
            }
            else
            {
				//show an error
				logger.Debug("WebSocketService.Send - Missing Username or Credentials.");
			}
        }

        private void SendDiscoverBases(List<string> bases)
        {
            if (credentialsChecked && !string.IsNullOrEmpty(username))
            {
                var msg = new WSMessage
                {
                    MessagDateTime = DateTime.Now,
                    Type = WSMessageType.DiscoverBases,
                    Text = JsonConvert.SerializeObject(bases),
                    UserId = username
                };

                string serialisedMessage = JsonConvert.SerializeObject(msg);
                logger.Debug("send discover bases");
                SendMessageAsync(serialisedMessage);
            }
            else
            {
				//show an error
				logger.Debug("WebSocketService.Send - Missing Username or Credentials.");
			}
        }

        public void SendBaseStatus(BaseStatus b)
        {
            if (credentialsChecked && !string.IsNullOrEmpty(username))
            {
                var msg = new WSMessage
                {
                    MessagDateTime = DateTime.Now,
                    Type = WSMessageType.BaseStatus,
                    Text = JsonConvert.SerializeObject(b),
                    UserId = username
                };

                string serialisedMessage = JsonConvert.SerializeObject(msg);
                logger.Debug("send base connected");
                SendMessageAsync(serialisedMessage);
            }
            else
            {
				//show an error
				logger.Debug("WebSocketService.Send - Missing Username or Credentials.");
			}
        }

        public void SendCollarConnected(Collar c)
        {
            if (credentialsChecked && !string.IsNullOrEmpty(username))
            {
                var msg = new WSMessage
                {
                    MessagDateTime = DateTime.Now,
                    Type = WSMessageType.Collar,
                    Text = JsonConvert.SerializeObject(c),
                    UserId = username
                };

                string serialisedMessage = JsonConvert.SerializeObject(msg);
                logger.Debug("send collar connected");
                SendMessageAsync(serialisedMessage);
            }
            else
            {
				//show an error
				logger.Debug("WebSocketService.Send - Missing Username or Credentials.");
			}
        }

        public void SendConnectedDeviceInfo()
        {
            if (credentialsChecked && !string.IsNullOrEmpty(username))
            {
                string type = string.Empty;
                try
                {
                    type = Device.Idiom.ToString();
                }
                catch (Exception e)
                {
                    logger.Info(e.Message);
                }
                string name, model, manufacturer, osversion;
                if (!GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform))
                {
                    name = DeviceInfo.Name;
                    model = DeviceInfo.Model;
                    manufacturer = DeviceInfo.Manufacturer;
                    osversion = DeviceInfo.VersionString;
                }
                else
                {
                    name = Environment.MachineName;
                    model = "";
                    manufacturer = "";
                    osversion = Environment.OSVersion.ToString();
                }

                ConnectedDevice d = new ConnectedDevice
                {
                    Type = type,
                    Platform = Device.RuntimePlatform,
                    Name = name,
                    Model = model,
                    Manufacturer = manufacturer,
                    OSVersion = osversion
                };

                var msg = new WSMessage
                {
                    MessagDateTime = DateTime.Now,
                    Type = WSMessageType.DeviceInfo,
                    Text = JsonConvert.SerializeObject(d),
                    UserId = username
                };

                string serialisedMessage = JsonConvert.SerializeObject(msg);
                logger.Debug("send device info");
                SendMessageAsync(serialisedMessage);
            }
            else
            {
				//show an error
				logger.Debug("WebSocketService.Send - Missing Username or Credentials.");
			}
        }

        public void SendLogin(string password)
        {
            if (!string.IsNullOrEmpty(username))
            {
                var msg = new WSMessage
                {
                    MessagDateTime = DateTime.Now,
                    Type = WSMessageType.Login,
                    Text = password,
                    UserId = username
                };

                string serialisedMessage = JsonConvert.SerializeObject(msg);
                logger.Debug("send login");
                SendMessageAsync(serialisedMessage);
            }
            else
            {
				//show an error
				logger.Debug("WebSocketService.Send - Missing Username or Credentials.");
			}
        }

        public async void SendMessageAsync(string message)
        {
            string serialisedMessage = message;

            byte[] byteMessage = Encoding.UTF8.GetBytes(serialisedMessage);
            var segment = new ArraySegment<byte>(byteMessage);
            Console.WriteLine($"Websocket state {client.State}");
            await _semaphore.WaitAsync();
            try
            {
                await client.SendAsync(segment, WebSocketMessageType.Text, true, cts.Token);
            }
            catch (Exception e)
            {
                //closed
                MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), false);
                logger.Debug("web socket close when sending messages");
                User cred = _loginDataStore.GetCredentials();
                var username = cred.Username;
                var password = cred.Password;
                client = new ClientWebSocket();
                await ConnectToServerAsync(username, password);
            }
            finally
            {
                _semaphore.Release();
            }
            Console.WriteLine($"Websocket message sent");
        }

    }
}
