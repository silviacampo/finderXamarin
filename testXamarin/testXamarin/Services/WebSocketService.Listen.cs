using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using testXamarin.Models;
using Xamarin.Forms;

namespace testXamarin.Services
{
    public partial class WebSocketService : IWebSocketService
    {
        private async Task Listen(ClientWebSocket client)
        {
            try
            {
                while (true)
                {
                    WebSocketReceiveResult result;
                    var message = new ArraySegment<byte>(new byte[4096]);
                    do
                    {
                        try
                        {
                            result = await client.ReceiveAsync(message, cts.Token);
                            if (result.MessageType == WebSocketMessageType.Close)
                            {
                                Console.WriteLine($"Websocket state {client.State}");
                                if (GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform) || HasNetworkAccess())
                                {
                                    MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), false);
                                    client = new ClientWebSocket();
                                    await client.ConnectAsync(new Uri(wssurl), cts.Token);
                                    Console.WriteLine($"Reconnecting - Websocket state {client.State}");
                                }
                                return;
                            }
                        }
                        catch (WebSocketException e)
                        {
                            Console.WriteLine($"Websocket state {client.State}");

                            if (GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform) || HasNetworkAccess())
                            {
                                client = new ClientWebSocket();
                                await client.ConnectAsync(new Uri(wssurl), cts.Token);
                                Console.WriteLine($"Reconnecting - Websocket state {client.State}");
                            }
                            return;
                        }

                        var messageBytes = message.Skip(message.Offset).Take(result.Count).ToArray();
                        string serialisedMessage = Encoding.UTF8.GetString(messageBytes);
                        Console.WriteLine($"Received: {serialisedMessage}");

                        HandleMessages(serialisedMessage);

                        Console.WriteLine($"End of message: {result.EndOfMessage}");
                    } while (!result.EndOfMessage);
                }
            }
            catch (Exception e)
            {
                //logger.Error("Listen: " + e);
            }
        }

        private void HandleMessages(string message)
        {
            try
            {
                var msg = JsonConvert.DeserializeObject<WSMessage>(message);
                if (msg.Type == WSMessageType.Login)
                {
                    credentialsChecked = true;
                    if (deviceGuid == string.Empty)
                    {
                        SendConnectedDeviceInfo();
                    }
                }
                else if (msg.Type == WSMessageType.Bases)
                { //initialization list from website
                    _baseDataStore.StoreItems(msg.Text);
                    MessagingCenter.Send<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString(), JsonConvert.DeserializeObject<List<Base>>(msg.Text));
                }
                else if (msg.Type == WSMessageType.Base)
                { //add base in website
                    _baseDataStore.InsertItem(msg.Text);
                    MessagingCenter.Send<IWebSocketService, Base>(this, MessagingCenterService.Items.NewBase.ToString(), JsonConvert.DeserializeObject<Base>(msg.Text));
                }
                else if (msg.Type == WSMessageType.BaseCore) //edit base in website
                {
                    _baseDataStore.UpdateItemCore(msg.Text);
                    MessagingCenter.Send<IWebSocketService, BaseCore>(this, MessagingCenterService.Items.UpdateBaseCore.ToString(), JsonConvert.DeserializeObject<BaseCore>(msg.Text));
                }
                else if (msg.Type == WSMessageType.BaseStatus) //base connected to other device
                {
                    _baseDataStore.UpdateItemStatus(msg.Text);
                    MessagingCenter.Send<IWebSocketService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), JsonConvert.DeserializeObject<BaseStatus>(msg.Text));
                }
                else if (msg.Type == WSMessageType.DeletedBase) //base deleted
                {
                    _baseDataStore.RemoveItem(int.Parse(msg.Text));
                    MessagingCenter.Send<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveBase.ToString(), int.Parse(msg.Text));
                }
                else if (msg.Type == WSMessageType.Collars)
                { //initialization list from website
                    _collarDataStore.StoreItems(msg.Text);
                    MessagingCenter.Send<IWebSocketService, List<Collar>>(this, MessagingCenterService.Items.StoreCollars.ToString(), JsonConvert.DeserializeObject<List<Collar>>(msg.Text));
                }
                else if (msg.Type == WSMessageType.Collar)
                {  //add collar in website
                    _collarDataStore.InsertItem(msg.Text);
                    MessagingCenter.Send<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString(), JsonConvert.DeserializeObject<Collar>(msg.Text));
                }
                else if (msg.Type == WSMessageType.CollarCore) //edit collar in website
                {
                    _collarDataStore.UpdateItemCore(msg.Text);
                    MessagingCenter.Send<IWebSocketService, CollarCore>(this, MessagingCenterService.Items.UpdateCollarCore.ToString(), JsonConvert.DeserializeObject<CollarCore>(msg.Text));
                }
                else if (msg.Type == WSMessageType.CollarStatus) //collar connected to other device
                {
                    try
                    {
                        _collarDataStore.UpdateItemStatus(msg.Text);
                        MessagingCenter.Send<IWebSocketService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), JsonConvert.DeserializeObject<CollarStatus>(msg.Text));

                    }
                    catch (Exception e)
                    {
                        //logger.Error(e.Message);
                    }
                }
                else if (msg.Type == WSMessageType.DeletedCollar) //collar deleted
                {
                    _collarDataStore.RemoveItem(int.Parse(msg.Text));
                    MessagingCenter.Send<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveCollar.ToString(), int.Parse(msg.Text));
                }
                else if (msg.Type == WSMessageType.DeviceInfo)
                {
                    deviceGuid = msg.Text;
                    _deviceInfoDataStore.StoreId(deviceGuid);
                }
                else if (msg.Type == WSMessageType.DeviceBanned)
                {
                    bool banned = bool.Parse(msg.Text);
                    if (banned)
                    {
                        _baseDataStore.RemoveItems();
                        _collarDataStore.RemoveItems();
                        _loginDataStore.RemoveCredentials();
                    }
                }
                else if (msg.Type == WSMessageType.MissingSubscription)
                {
                    bool missing = bool.Parse(msg.Text);
                    _loginDataStore.StoreMissingSubscription(missing);
                    MessagingCenter.Send<IWebSocketService, bool>(this, MessagingCenterService.Items.MissingSubscription.ToString(), missing);
                }
                else if (msg.Type == WSMessageType.DownloadFile)
                {
                    List<string> listFileUrl = JsonConvert.DeserializeObject<List<string>>(msg.Text);

                    foreach (string fileUrl in listFileUrl)
                    {
                        string path = _downloadFileService.DownloadFile(fileUrl);
                        if (path != string.Empty)
                        {
                            MessagingCenter.Send<IWebSocketService, string>(this, MessagingCenterService.Items.DownloadFile.ToString(), path);
                        }
                    }
                }
                else if (msg.Type == WSMessageType.SwitchMode)
                {
                    ConfigMode config = JsonConvert.DeserializeObject<ConfigMode>(msg.Text);
                    _collarDataStore.UpdateItemConfig((int)config.CollarNumber, config.Type);
                    MessagingCenter.Send<IWebSocketService, ConfigMode>(this, MessagingCenterService.Items.SwitchMode.ToString(), config);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Invalide message format. {ex.Message}");
            }
        }
    }
}
