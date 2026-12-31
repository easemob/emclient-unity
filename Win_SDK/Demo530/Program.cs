using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using AgoraChat;
using AgoraChat.MessageBody;
using ChatGroup = AgoraChat.Group;

class Unity530Demo
{
    static int Passed = 0;
    static int Failed = 0;

    static void Pass(string name, string detail = "")
    {
        Passed++;
        Console.WriteLine($"[PASS] {name}" + (string.IsNullOrEmpty(detail) ? "" : $" -- {detail}"));
    }

    static void Fail(string name, string detail)
    {
        Failed++;
        Console.WriteLine($"[FAIL] {name} -- {detail}");
    }

    class DemoConfig
    {
        public string AppKey = "";
        public string RestHost = "";
        public string WsHost = "";
        public int WsPort = 443;
        public string ClientId = "";
        public string ClientSecret = "";
        public string User1 = "unity530_win_u1";
        public string User2 = "unity530_win_u2";
        public string Password = "1";
        public string Token = "";
        public string NativeLib = "";
        public bool Interactive = false;
    }

    static DemoConfig ParseArgs(string[] args)
    {
        var cfg = new DemoConfig();
        string yamlPath = "";
        for (int i = 0; i < args.Length; i++)
        {
            string a = args[i];
            string Next() => (i + 1 < args.Length) ? args[++i] : "";
            switch (a)
            {
                case "--config": yamlPath = Next(); break;
                case "--appkey": cfg.AppKey = Next(); break;
                case "--rest": cfg.RestHost = Next(); break;
                case "--wss":
                    var ws = Next();
                    if (ws.Contains(':'))
                    {
                        var sp = ws.Split(':');
                        cfg.WsHost = sp[0];
                        if (int.TryParse(sp[1], out int p)) cfg.WsPort = p;
                    }
                    else cfg.WsHost = ws;
                    break;
                case "--ws-port": if (int.TryParse(Next(), out int wp)) cfg.WsPort = wp; break;
                case "--user": cfg.User1 = Next(); break;
                case "--peer": cfg.User2 = Next(); break;
                case "--token": cfg.Token = Next(); break;
                case "--native-lib": cfg.NativeLib = Next(); break;
                case "--interactive": cfg.Interactive = true; break;
                case "-h":
                case "--help":
                    PrintUsage();
                    Environment.Exit(0);
                    break;
            }
        }

        if (!string.IsNullOrEmpty(yamlPath))
        {
            string text = File.ReadAllText(yamlPath);
            string GetVal(string key)
            {
                var m = Regex.Match(text, $@"^\s*{Regex.Escape(key)}:\s*['""]?([^'""\r\n]+?)['""]?\s*$", RegexOptions.Multiline);
                return m.Success ? m.Groups[1].Value.Trim() : "";
            }
            if (string.IsNullOrEmpty(cfg.AppKey)) cfg.AppKey = GetVal("appkey");
            if (string.IsNullOrEmpty(cfg.RestHost)) cfg.RestHost = GetVal("rest_host");
            if (string.IsNullOrEmpty(cfg.WsHost)) cfg.WsHost = GetVal("websocket_host");
            if (int.TryParse(GetVal("websocket_port"), out int p)) cfg.WsPort = p;
            cfg.ClientId = GetVal("client_id");
            cfg.ClientSecret = GetVal("client_secret");
            string pwd = GetVal("user_login_password");
            if (!string.IsNullOrEmpty(pwd)) cfg.Password = pwd;
        }
        return cfg;
    }

    static void PrintUsage()
    {
        Console.WriteLine(@"Unity 5.3.0 Desktop (Windows / macOS) C# SDK Demo
Usage:
  1) Automated E2E with QA local YAML:
     Unity530WinDemo --config <path-to-tke-sdb.local.yaml>

  2) Automated E2E with explicit WSS endpoint + user token:
     Unity530WinDemo --appkey <org#app> --rest <http://host> --wss <ws-host:443> --user <uid> --peer <uid2> --token <im-token>

  3) Interactive CLI mode (append --interactive):
     Unity530WinDemo --appkey <org#app> --rest <http://host> --wss <ws-host:443> --user <uid> --token <im-token> --interactive

Optional:
  --native-lib <path>   Explicit path to ChatCWrapper.dll (Windows) or ChatCWrapper (macOS bundle)
");
    }

    static async Task<string> ProvisionUsersAndMintToken(DemoConfig cfg)
    {
        if (!string.IsNullOrEmpty(cfg.Token)) return cfg.Token;
        if (string.IsNullOrEmpty(cfg.ClientId) || string.IsNullOrEmpty(cfg.ClientSecret))
            throw new Exception("Provide either --token <im-token> or --config <yaml-with-client-credentials>.");

        var parts = cfg.AppKey.Split('#');
        string baseUrl = $"{cfg.RestHost.TrimEnd('/')}/{parts[0]}/{parts[1]}";
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

        var adminBody = JsonSerializer.Serialize(new
        {
            grant_type = "client_credentials",
            client_id = cfg.ClientId,
            client_secret = cfg.ClientSecret
        });
        var adminResp = await http.PostAsync($"{baseUrl}/token", new StringContent(adminBody, Encoding.UTF8, "application/json"));
        string adminJson = await adminResp.Content.ReadAsStringAsync();
        if (!adminResp.IsSuccessStatusCode)
            throw new Exception($"Admin token HTTP {(int)adminResp.StatusCode}: {adminJson}");
        using var adminDoc = JsonDocument.Parse(adminJson);
        string adminToken = adminDoc.RootElement.GetProperty("access_token").GetString();

        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        foreach (var u in new[] { cfg.User1, cfg.User2 })
        {
            var userBody = JsonSerializer.Serialize(new { username = u, password = cfg.Password });
            var resp = await http.PostAsync($"{baseUrl}/users", new StringContent(userBody, Encoding.UTF8, "application/json"));
            _ = await resp.Content.ReadAsStringAsync();
        }

        var tokenBody = JsonSerializer.Serialize(new
        {
            grant_type = "inherit",
            username = cfg.User1,
            autoCreateUser = true,
            ttl = 3600
        });
        var tokResp = await http.PostAsync($"{baseUrl}/token", new StringContent(tokenBody, Encoding.UTF8, "application/json"));
        string tokJson = await tokResp.Content.ReadAsStringAsync();
        if (!tokResp.IsSuccessStatusCode)
        {
            http.DefaultRequestHeaders.Authorization = null;
            var pwBody = JsonSerializer.Serialize(new { grant_type = "password", username = cfg.User1, password = cfg.Password });
            tokResp = await http.PostAsync($"{baseUrl}/token", new StringContent(pwBody, Encoding.UTF8, "application/json"));
            tokJson = await tokResp.Content.ReadAsStringAsync();
            if (!tokResp.IsSuccessStatusCode)
                throw new Exception($"User token HTTP {(int)tokResp.StatusCode}: {tokJson}");
        }
        using var tokDoc = JsonDocument.Parse(tokJson);
        return tokDoc.RootElement.GetProperty("access_token").GetString();
    }

    static Task<(bool ok, int code, string desc)> AwaitCall(Action<CallBack> invoke, int timeoutMs = 15000)
    {
        var tcs = new TaskCompletionSource<(bool, int, string)>(TaskCreationOptions.RunContinuationsAsynchronously);
        invoke(new CallBack(
            onSuccess: () => tcs.TrySetResult((true, 0, "")),
            onError: (c, d) => tcs.TrySetResult((false, c, d ?? ""))
        ));
        return WithTimeout(tcs.Task, timeoutMs, (false, -1, "timeout"));
    }

    static Task<(bool ok, T val, int code, string desc)> AwaitValue<T>(Action<ValueCallBack<T>> invoke, int timeoutMs = 15000)
    {
        var tcs = new TaskCompletionSource<(bool, T, int, string)>(TaskCreationOptions.RunContinuationsAsynchronously);
        invoke(new ValueCallBack<T>(
            onSuccess: (v) => tcs.TrySetResult((true, v, 0, "")),
            onError: (c, d) => tcs.TrySetResult((false, default, c, d ?? ""))
        ));
        return WithTimeout(tcs.Task, timeoutMs, (false, default, -1, "timeout"));
    }

    static async Task<T> WithTimeout<T>(Task<T> task, int timeoutMs, T fallback)
    {
        var done = await Task.WhenAny(task, Task.Delay(timeoutMs));
        return done == task ? await task : fallback;
    }

    class ConnListener : IConnectionDelegate
    {
        public TaskCompletionSource<bool> Connected = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource<(string user, int code)> DbOpened = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource<(DataSyncType type, int code)> SyncFinished = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public void OnConnected() { Console.WriteLine("[EVT] OnConnected"); Connected.TrySetResult(true); }
        public void OnDisconnected() { Console.WriteLine("[EVT] OnDisconnected"); }
        public void OnLoggedOtherDevice(string deviceName, string info) { Console.WriteLine($"[EVT] OnLoggedOtherDevice({deviceName})"); }
        public void OnRemovedFromServer() { Console.WriteLine("[EVT] OnRemovedFromServer"); }
        public void OnForbidByServer() { Console.WriteLine("[EVT] OnForbidByServer"); }
        public void OnChangedIMPwd() { }
        public void OnLoginTooManyDevice() { }
        public void OnKickedByOtherDevice() { }
        public void OnAuthFailed() { Console.WriteLine("[EVT] OnAuthFailed"); }
        public void OnTokenExpired() { Console.WriteLine("[EVT] OnTokenExpired"); }
        public void OnTokenWillExpire() { Console.WriteLine("[EVT] OnTokenWillExpire"); }
        public void OnAppActiveNumberReachLimitation() { }
        public void OnOfflineMessageSyncStart() { Console.WriteLine("[EVT] OnOfflineMessageSyncStart"); }
        public void OnOfflineMessageSyncFinish() { Console.WriteLine("[EVT] OnOfflineMessageSyncFinish"); }
        public void OnSyncDataStart(DataSyncType type) { Console.WriteLine($"[EVT] OnSyncDataStart({type})"); }
        public void OnSyncDataFinished(DataSyncType type, Error error) { Console.WriteLine($"[EVT] OnSyncDataFinished({type}, code={error?.Code})"); SyncFinished.TrySetResult((type, error?.Code ?? 0)); }
        public void OnDatabaseOpened(string username, Error error) { Console.WriteLine($"[EVT] OnDatabaseOpened({username}, code={error?.Code})"); DbOpened.TrySetResult((username, error?.Code ?? 0)); }
    }

    class ChatListener : IChatManagerDelegate
    {
        public void OnMessagesReceived(List<Message> messages)
        {
            foreach (var m in messages)
                Console.WriteLine($"[EVT] OnMessagesReceived id={m.MsgId} from={m.From} bodies={m.Bodies?.Count}");
        }
        public void OnCmdMessagesReceived(List<Message> messages) { }
        public void OnMessageReadReceipts(List<MessageReceipt> receipts) { Console.WriteLine($"[EVT] OnMessageReadReceipts count={receipts?.Count}"); }
        public void OnMessagesDelivered(List<Message> messages) { }
        public void OnMessagesRecalled(List<RecallMessageInfo> recallMessagesInfo) { }
        public void OnConversationsUpdate() { }
        public void MessageReactionDidChange(List<MessageReactionChange> list) { }
        public void OnMessageContentChanged(Message msg, string operatorId, long operationTime) { }
        public void OnMessagePinChanged(string messageId, string conversationId, bool isPinned, string operatorId, long operationTime) { }
        public void OnStreamMessagesReceived(List<Message> messages) { Console.WriteLine($"[EVT] OnStreamMessagesReceived count={messages?.Count}"); }
        public void OnReactionChangedV2(List<MessageReactionChangeV2> changes) { Console.WriteLine($"[EVT] OnReactionChangedV2 count={changes?.Count}"); }
    }

    class UserInfoListener : IUserInfoManagerDelegate
    {
        public void OnSelfUserInfoUpdate(UserInfo userInfo) { Console.WriteLine($"[EVT] OnSelfUserInfoUpdate nick={userInfo?.NickName}"); }
        public void OnUserInfoUpdate(List<UserInfo> userInfos) { Console.WriteLine($"[EVT] OnUserInfoUpdate count={userInfos?.Count}"); }
    }

    static async Task RunInteractive(DemoConfig cfg)
    {
        Console.WriteLine("Interactive commands: send <to> <text> | multibody <to> <text> | react-add <msgId> <key> | react-rem <msgId> <key> | group <name> | status | quit");
        while (true)
        {
            Console.Write("em530> ");
            string line = Console.ReadLine();
            if (line == null) break;
            var parts = line.Trim().Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) continue;
            string cmd = parts[0].ToLowerInvariant();
            if (cmd == "quit" || cmd == "exit") break;
            if (cmd == "status")
            {
                Console.WriteLine($"user={SDKClient.Instance.CurrentUsername} state={SDKClient.Instance.ConnectionState} ntpMs={SDKClient.Instance.GetCorrectedTimestampMs()}");
            }
            else if (cmd == "send" && parts.Length >= 3)
            {
                var msg = Message.CreateTextSendMessage(parts[1], parts[2]);
                var r = await AwaitCall(cb => SDKClient.Instance.ChatManager.SendMessage(ref msg, cb));
                Console.WriteLine($"send ok={r.ok} code={r.code} msgId={msg.MsgId}");
            }
            else if (cmd == "multibody" && parts.Length >= 3)
            {
                var msg = Message.CreateSendMessage(parts[1], new List<IMessageBody>
                {
                    new TextBody(parts[2]),
                    new LocationBody(39.9042, 116.4074, "Beijing", "EM-Tower")
                });
                var r = await AwaitCall(cb => SDKClient.Instance.ChatManager.SendMessage(ref msg, cb));
                Console.WriteLine($"multibody ok={r.ok} code={r.code} msgId={msg.MsgId}");
            }
            else if (cmd == "react-add" && parts.Length >= 3)
            {
                var r = await AwaitCall(cb => SDKClient.Instance.ChatManager.AddReactionV2(parts[1], new ReactionInputV2(parts[2], 5, "{\"src\":\"win\"}"), null, cb));
                Console.WriteLine($"react-add ok={r.ok} code={r.code} desc={r.desc}");
            }
            else if (cmd == "react-rem" && parts.Length >= 3)
            {
                var r = await AwaitValue<MessageReactionDetailV2>(cb => SDKClient.Instance.ChatManager.RemoveReactionV2(parts[1], parts[2], cb));
                Console.WriteLine($"react-rem ok={r.ok} code={r.code}");
            }
            else if (cmd == "group" && parts.Length >= 2)
            {
                var g = await AwaitValue<ChatGroup>(cb => SDKClient.Instance.GroupManager.CreateGroup(parts[1], new GroupOptions(isPublic: true, allowInvites: true), desc: "Win530", callback: cb));
                Console.WriteLine($"group ok={g.ok} code={g.code} id={g.val?.GroupId}");
            }
            else
            {
                Console.WriteLine("Unknown or incomplete command.");
            }
        }
    }

    static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        var cfg = ParseArgs(args);
        if (string.IsNullOrEmpty(cfg.AppKey))
        {
            PrintUsage();
            return 2;
        }

        if (!string.IsNullOrEmpty(cfg.NativeLib))
        {
            NativeLibrary.SetDllImportResolver(typeof(CWrapperNative).Assembly, (name, asm, sp) =>
                name == "ChatCWrapper" ? NativeLibrary.Load(cfg.NativeLib) : IntPtr.Zero);
        }

        Console.WriteLine($"=== Unity 5.3.0 Desktop C# Demo ({RuntimeInformation.OSDescription.Trim()} / {RuntimeInformation.ProcessArchitecture}) ===");
        Console.WriteLine($"AppKey: {cfg.AppKey} | REST: {cfg.RestHost} | WSS: {cfg.WsHost}:{cfg.WsPort}");

        string userToken = await ProvisionUsersAndMintToken(cfg);
        Pass("REST.AuthReady", $"user={cfg.User1}, peer={cfg.User2}, tokenLen={userToken.Length}");

        string dataDir = Path.Combine(Path.GetTempPath(), $"unity530-demo-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}");
        Directory.CreateDirectory(dataDir);

        using var cts = new CancellationTokenSource();
        var pumpThread = new Thread(() =>
        {
            while (!cts.IsCancellationRequested)
            {
                try { DemoBridge.PumpCallbacks(); } catch (Exception ex) { Console.WriteLine("[PUMP-ERR] " + ex); }
                Thread.Sleep(10);
            }
        }) { IsBackground = true };
        pumpThread.Start();

        try
        {
            var opts = Options.InitOptionsWithAppKey(cfg.AppKey);
            if (!string.IsNullOrEmpty(cfg.RestHost) || !string.IsNullOrEmpty(cfg.WsHost))
            {
                opts.EnableDNSConfig = false;
                opts.UsingHttpsOnly = false;
                if (!string.IsNullOrEmpty(cfg.RestHost)) opts.RestServer = cfg.RestHost;
                if (!string.IsNullOrEmpty(cfg.WsHost))
                {
                    opts.WebSocketServer = cfg.WsHost;
                    opts.WebSocketPort = cfg.WsPort;
                    opts.EnableTLSConnection = true;
                }
            }
            opts.SDKDataPath = dataDir;
            opts.EnableUserInfo = true;
            opts.EnableChatroomConversation = false;
            opts.DataSyncType = DataSyncType.Conversations | DataSyncType.Contacts | DataSyncType.JoinedGroups;
            opts.DisconnectNotifyThreshold = 10;
            opts.AutoFetchReactionLatestUsers = false;

            int initRet = SDKClient.Instance.InitWithOptions(opts);
            if (initRet == 0) Pass("T1.InitWithOptions", $"ret={initRet}");
            else { Fail("T1.InitWithOptions", $"ret={initRet}"); return 1; }

            var connListener = new ConnListener();
            var chatListener = new ChatListener();
            var userInfoListener = new UserInfoListener();
            SDKClient.Instance.AddConnectionDelegate(connListener);
            SDKClient.Instance.ChatManager.AddChatManagerDelegate(chatListener);
            SDKClient.Instance.UserInfoManager.AddUserInfoManagerDelegate(userInfoListener);

            var loginRes = await AwaitCall(cb => SDKClient.Instance.LoginWithToken(cfg.User1, userToken, cb), 20000);
            if (!loginRes.ok) { Fail("T2.LoginWithToken", $"code={loginRes.code}, desc={loginRes.desc}"); return 1; }

            await WithTimeout(connListener.Connected.Task, 10000, false);
            var dbOpen = await WithTimeout(connListener.DbOpened.Task, 5000, ("", -1));
            var syncDone = await WithTimeout(connListener.SyncFinished.Task, 10000, (DataSyncType.None, -1));

            var connState = SDKClient.Instance.ConnectionState;
            long ntpMs = SDKClient.Instance.GetCorrectedTimestampMs();
            if (connState == ConnectionState.Connected && SDKClient.Instance.CurrentUsername == cfg.User1 && ntpMs > 1700000000000)
                Pass("T2.LoginWithToken+State+NTP", $"user={cfg.User1}, state={connState}, ntpMs={ntpMs}, dbOpen=({dbOpen.Item1},{dbOpen.Item2})");
            else
                Fail("T2.LoginWithToken+State+NTP", $"user={SDKClient.Instance.CurrentUsername}, state={connState}, ntpMs={ntpMs}");

            if (cfg.Interactive)
            {
                await RunInteractive(cfg);
            }
            else
            {
                // T3: Multi-Body + MessageControl + Chinese UTF-8 round-trip
                string zhText = $"Unity 5.3.0 中文测试 {DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
                var multiMsg = Message.CreateSendMessage(cfg.User2, new List<IMessageBody>
                {
                    new TextBody(zhText),
                    new LocationBody(39.9042, 116.4074, "北京市朝阳区", "环信大厦")
                });
                multiMsg.IsNeedReadReceipt = true;
                multiMsg.ConversationUpdateEnabled = true;
                multiMsg.UnreadEnabled = true;
                multiMsg.HistoryStorageEnabled = true;

                var sendRes = await AwaitCall(cb => SDKClient.Instance.ChatManager.SendMessage(ref multiMsg, cb), 15000);
                if (sendRes.ok && !string.IsNullOrEmpty(multiMsg.MsgId))
                {
                    var loaded = SDKClient.Instance.ChatManager.LoadMessage(multiMsg.MsgId);
                    var tb = loaded?.Bodies?.Count > 0 ? loaded.Bodies[0] as TextBody : null;
                    bool ok = loaded != null && loaded.Bodies.Count == 2 && tb?.Text == zhText && loaded.Bodies[1] is LocationBody && loaded.IsNeedReadReceipt;
                    if (ok) Pass("T3.MultiBody+UTF8+MessageControl", $"msgId={multiMsg.MsgId}, bodies=2, utf8Ok=True");
                    else Fail("T3.MultiBody+UTF8+MessageControl", $"msgId={multiMsg.MsgId}, bodies={loaded?.Bodies?.Count}, text='{tb?.Text}'");
                }
                else Fail("T3.MultiBody+UTF8+MessageControl", $"code={sendRes.code}, desc={sendRes.desc}");

                // T4: Conversation 5.x
                var convRes = await AwaitValue<CursorResult<Conversation>>(cb => SDKClient.Instance.ChatManager.GetConversationsFromDB("", 20, cb));
                if (convRes.ok && convRes.val?.Data?.Count > 0)
                {
                    var conv = SDKClient.Instance.ChatManager.GetConversation(cfg.User2, ConversationType.Chat, false);
                    long readTs = conv != null ? conv.GetReadTimestamp() : -1;
                    var clr1 = await AwaitCall(cb => SDKClient.Instance.ChatManager.ClearConversationUnreadMessageCount(cfg.User2, cb));
                    SDKClient.Instance.ChatManager.CleanConversationsMemoryCache();
                    Pass("T4.Conversation5x", $"dbConvs={convRes.val.Data.Count}, readTs={readTs}, clearUnreadOk={clr1.ok}");
                }
                else Fail("T4.Conversation5x", $"code={convRes.code}, desc={convRes.desc}");

                // T5: Reaction V2 9 APIs
                if (sendRes.ok && !string.IsNullOrEmpty(multiMsg.MsgId))
                {
                    string mid = multiMsg.MsgId;
                    string rKey = "unity_win_like";
                    var addR = await AwaitCall(cb => SDKClient.Instance.ChatManager.AddReactionV2(mid, new ReactionInputV2(rKey, 5, "{\"os\":\"win\"}"), null, cb));
                    if (!addR.ok) Fail("T5.ReactionV2.Add", $"code={addR.code}, desc={addR.desc}");
                    else
                    {
                        var state1 = SDKClient.Instance.ChatManager.GetOwnReactionStateV2(mid, rKey);
                        bool known1 = SDKClient.Instance.ChatManager.GetLocalOwnReactionsV2(mid, out var own1);
                        var sum1 = SDKClient.Instance.ChatManager.GetLocalReactionSummaryV2(mid);
                        await Task.Delay(1200);
                        var updR = await AwaitValue<MessageReactionDetailV2>(cb =>
                            SDKClient.Instance.ChatManager.UpdateReactionV2(mid, new ReactionUpdateV2(rKey).SetScore(9).SetExt("{\"os\":\"win11\"}"), cb));
                        var listR = await AwaitValue<Dictionary<string, FetchReactionResultV2>>(cb =>
                            SDKClient.Instance.ChatManager.FetchReactionListV2(new List<string> { mid }, cb));
                        var latestR = await AwaitValue<Dictionary<string, FetchReactionLatestUsersResultV2>>(cb =>
                            SDKClient.Instance.ChatManager.FetchReactionLatestUsersV2(new List<string> { mid }, cb));
                        var detailR = await AwaitValue<CursorResult<MessageReactionDetailV2>>(cb =>
                            SDKClient.Instance.ChatManager.FetchReactionDetailV2(mid, rKey, "", 20, cb));
                        var remR = await AwaitValue<MessageReactionDetailV2>(cb =>
                            SDKClient.Instance.ChatManager.RemoveReactionV2(mid, rKey, cb));
                        var state2 = SDKClient.Instance.ChatManager.GetOwnReactionStateV2(mid, rKey);

                        bool allOk = state1 == OwnReactionStateV2.Added && known1 && own1.Contains(rKey)
                            && (sum1?.Reactions?.Count ?? 0) >= 1 && updR.ok && updR.val?.Score == 9
                            && listR.ok && latestR.ok && detailR.ok && (detailR.val?.Data?.Count ?? 0) >= 1
                            && remR.ok && state2 == OwnReactionStateV2.NotAdded;
                        string info = $"state1={state1}, updScore={updR.val?.Score}({updR.code}), list={listR.ok}, latest={latestR.ok}, detail={detailR.val?.Data?.Count}, rem={remR.ok}({remR.code}), state2={state2}";
                        if (allOk) Pass("T5.ReactionV2.Full9APIs", info);
                        else Fail("T5.ReactionV2.Full9APIs", info);
                    }
                }

                // T6: Group 5.x + NameCard + DestroyGroup
                string grpName = "unity530_win_grp_" + DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                var createGrp = await AwaitValue<ChatGroup>(cb =>
                    SDKClient.Instance.GroupManager.CreateGroup(grpName, new GroupOptions(isPublic: true, allowInvites: true, maxCount: 100), desc: "Win530 E2E", callback: cb));
                if (createGrp.ok && !string.IsNullOrEmpty(createGrp.val?.GroupId))
                {
                    string gid = createGrp.val.GroupId;
                    try
                    {
                        var updGrp = await AwaitValue<ChatGroup>(cb =>
                            SDKClient.Instance.GroupManager.UpdateGroupOptions(gid, GroupOptionChangeType.AllowInvites,
                                new GroupOptions(isPublic: true, allowInvites: false, maxCount: 100), cb));
                        var setCard = await AwaitCall(cb => SDKClient.Instance.GroupManager.UpdateSelfNameCard(gid, "Win名片530", cb));
                        var fetchCards = await AwaitValue<List<GroupMemberInfo>>(cb => SDKClient.Instance.GroupManager.FetchNameCards(gid, new List<string> { cfg.User1 }, cb));
                        string cachedCard = SDKClient.Instance.GroupManager.GetGroupMemberNameCardFromCache(gid, cfg.User1);
                        string fetchedCard = fetchCards.val?.Count > 0 ? fetchCards.val[0].Namecard : "";
                        bool grpOk = createGrp.val.IsPublic && updGrp.ok && !updGrp.val.AllowInvites && setCard.ok && fetchCards.ok && fetchedCard == "Win名片530" && cachedCard == "Win名片530";
                        if (grpOk) Pass("T6.Group5x+NameCard", $"gid={gid}, card='{fetchedCard}'");
                        else Fail("T6.Group5x+NameCard", $"gid={gid}, upd={updGrp.code}, setCard={setCard.code}, fetched='{fetchedCard}', cached='{cachedCard}'");
                    }
                    finally
                    {
                        _ = await AwaitCall(cb => SDKClient.Instance.GroupManager.DestroyGroup(gid, cb));
                    }
                }
                else Fail("T6.Group5x+NameCard", $"CreateGroup code={createGrp.code}, desc={createGrp.desc}");

                // T7: UserInfo 5.x
                string nick = "Win530_" + (DateTimeOffset.UtcNow.ToUnixTimeSeconds() % 10000);
                var updInfo = await AwaitCall(cb => SDKClient.Instance.UserInfoManager.UpdateOwnInfo(new UserInfo { NickName = nick, Signature = "win11" }, cb));
                var subInfo = await AwaitCall(cb => SDKClient.Instance.UserInfoManager.SubscribeUserInfo(new List<string> { cfg.User2 }, cb));
                var fetchedSub = await AwaitValue<List<UserInfo>>(cb => SDKClient.Instance.UserInfoManager.FetchSubscribedUsers(cb));
                var localInfo = await AwaitValue<Dictionary<string, UserInfo>>(cb => SDKClient.Instance.UserInfoManager.GetUserInfoFromLocal(new List<string> { cfg.User1 }, cb));
                var unsubInfo = await AwaitCall(cb => SDKClient.Instance.UserInfoManager.UnsubscribeUserInfo(new List<string> { cfg.User2 }, cb));
                if (updInfo.ok && subInfo.ok && fetchedSub.ok && localInfo.ok && unsubInfo.ok)
                    Pass("T7.UserInfo5x", $"subCnt={fetchedSub.val?.Count}, localNick='{localInfo.val?[cfg.User1]?.NickName}'");
                else
                    Fail("T7.UserInfo5x", $"upd={updInfo.code}, sub={subInfo.code}, fetch={fetchedSub.code}, local={localInfo.code}, unsub={unsubInfo.code}");

                // T8: DeleteConversations + Logout(waitServerAck=true)
                var delConv = await AwaitCall(cb => SDKClient.Instance.ChatManager.DeleteConversations(new List<string> { cfg.User2 }, true, cb));
                var logoutRes = await AwaitCall(cb => SDKClient.Instance.Logout(false, true, cb), 10000);
                if (delConv.ok && logoutRes.ok) Pass("T8.DeleteConversations+LogoutWaitAck", "ok");
                else Fail("T8.DeleteConversations+LogoutWaitAck", $"delConv={delConv.code}, logout={logoutRes.code}");
            }
        }
        finally
        {
            cts.Cancel();
            pumpThread.Join(1000);
            DemoBridge.ShutdownNative();
            try { Directory.Delete(dataDir, true); } catch { }
        }

        Console.WriteLine($"\n=== SUMMARY: PASSED={Passed}, FAILED={Failed} ===");
        return Failed == 0 ? 0 : 1;
    }
}
