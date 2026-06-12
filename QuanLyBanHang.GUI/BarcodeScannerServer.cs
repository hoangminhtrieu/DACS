using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace QuanLyBanHang.GUI
{
    /// <summary>
    /// HTTP server nhỏ chạy ngầm, phục vụ trang quét mã vạch cho điện thoại.
    /// Điện thoại truy cập http://{IP}:5050 → mở camera quét → gửi kết quả về PC.
    /// </summary>
    public class BarcodeScannerServer : IDisposable
    {
        private HttpListener? _listener;
        private CancellationTokenSource? _cts;
        private readonly int _port;

        /// <summary>Callback khi nhận được mã vạch từ điện thoại.</summary>
        public event Action<string>? OnBarcodeScanned;

        /// <summary>Callback trả về thông tin SP để hiển thị trên điện thoại.</summary>
        public Func<string, (bool found, string name, string price)>? LookupProduct;

        public bool IsRunning => _listener?.IsListening ?? false;
        public string ServerUrl => $"http://{GetLocalIP()}:{_port}";

        public BarcodeScannerServer(int port = 5050)
        {
            _port = port;
        }

        public void Start()
        {
            if (IsRunning) return;

            _cts = new CancellationTokenSource();
            _listener = new HttpListener();
            _listener.Prefixes.Add($"http://+:{_port}/");

            try
            {
                _listener.Start();
                Task.Run(() => ListenLoop(_cts.Token));
            }
            catch (HttpListenerException)
            {
                // Fallback: bind chỉ localhost + local IP nếu không có quyền admin cho "+"
                _listener = new HttpListener();
                _listener.Prefixes.Add($"http://localhost:{_port}/");
                _listener.Prefixes.Add($"http://{GetLocalIP()}:{_port}/");
                _listener.Start();
                Task.Run(() => ListenLoop(_cts.Token));
            }
        }

        private bool _disposed = false;

        public void Stop()
        {
            try
            {
                if (_cts != null && !_cts.IsCancellationRequested)
                {
                    _cts.Cancel();
                }
            }
            catch (ObjectDisposedException) { }
            catch (AggregateException) { }

            try { _listener?.Stop(); } catch { }
            _listener = null;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            Stop();
            try { _cts?.Dispose(); } catch { }
            _cts = null;
        }

        private async Task ListenLoop(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested && _listener?.IsListening == true)
            {
                try
                {
                    var context = await _listener.GetContextAsync();
                    _ = Task.Run(() => HandleRequest(context));
                }
                catch (Exception) when (ct.IsCancellationRequested) { break; }
                catch (ObjectDisposedException) { break; }
                catch { /* Continue listening */ }
            }
        }

        private void HandleRequest(HttpListenerContext context)
        {
            var request = context.Request;
            var response = context.Response;

            // CORS headers for phone browsers
            response.Headers.Add("Access-Control-Allow-Origin", "*");
            response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
            response.Headers.Add("Access-Control-Allow-Headers", "Content-Type");

            try
            {
                if (request.HttpMethod == "OPTIONS")
                {
                    response.StatusCode = 200;
                    response.Close();
                    return;
                }

                if (request.HttpMethod == "GET" && request.Url?.AbsolutePath == "/")
                {
                    // Serve scanner HTML page
                    ServeHtml(response);
                }
                else if (request.HttpMethod == "POST" && request.Url?.AbsolutePath == "/scan")
                {
                    // Receive barcode from phone
                    HandleScan(request, response);
                }
                else
                {
                    response.StatusCode = 404;
                    WriteResponse(response, "Not Found");
                }
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                WriteResponse(response, ex.Message);
            }
        }

        private void HandleScan(HttpListenerRequest request, HttpListenerResponse response)
        {
            using var reader = new StreamReader(request.InputStream, request.ContentEncoding);
            string body = reader.ReadToEnd();

            string barcode = "";
            try
            {
                using var doc = JsonDocument.Parse(body);
                barcode = doc.RootElement.GetProperty("barcode").GetString() ?? "";
            }
            catch { barcode = body.Trim(); }

            if (string.IsNullOrEmpty(barcode))
            {
                WriteJson(response, new { success = false, message = "Mã vạch trống" });
                return;
            }

            // Lookup product info
            var result = LookupProduct?.Invoke(barcode) ?? (false, "", "");

            // Fire event to add to cart
            OnBarcodeScanned?.Invoke(barcode);

            if (result.found)
                WriteJson(response, new { success = true, message = $"✅ {result.name}", price = result.price, barcode });
            else
                WriteJson(response, new { success = false, message = $"❌ Không tìm thấy SP với mã: {barcode}", barcode });
        }

        private void ServeHtml(HttpListenerResponse response)
        {
            response.ContentType = "text/html; charset=utf-8";
            byte[] buffer = Encoding.UTF8.GetBytes(GetScannerHtml());
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.Close();
        }

        private void WriteResponse(HttpListenerResponse response, string text)
        {
            response.ContentType = "text/plain; charset=utf-8";
            byte[] buffer = Encoding.UTF8.GetBytes(text);
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.Close();
        }

        private void WriteJson(HttpListenerResponse response, object data)
        {
            response.ContentType = "application/json; charset=utf-8";
            string json = JsonSerializer.Serialize(data);
            byte[] buffer = Encoding.UTF8.GetBytes(json);
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.Close();
        }

        /// <summary>Lấy IP local của PC trong mạng WiFi.</summary>
        public static string GetLocalIP()
        {
            try
            {
                // Prefer WiFi/Ethernet adapter IP
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;

                    var props = ni.GetIPProperties();
                    foreach (var addr in props.UnicastAddresses)
                    {
                        if (addr.Address.AddressFamily == AddressFamily.InterNetwork
                            && !IPAddress.IsLoopback(addr.Address))
                            return addr.Address.ToString();
                    }
                }

                // Fallback
                using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0);
                socket.Connect("8.8.8.8", 65530);
                var endPoint = socket.LocalEndPoint as IPEndPoint;
                return endPoint?.Address.ToString() ?? "localhost";
            }
            catch { return "localhost"; }
        }

        private string GetScannerHtml() => @"<!DOCTYPE html>
<html lang=""vi"">
<head>
<meta charset=""UTF-8"">
<meta name=""viewport"" content=""width=device-width,initial-scale=1,maximum-scale=1,user-scalable=no"">
<title>📱 Máy Quét Mã Vạch</title>
<style>
*{margin:0;padding:0;box-sizing:border-box}
body{font-family:'Segoe UI',system-ui,sans-serif;background:#0f172a;color:#e2e8f0;
  min-height:100vh;display:flex;flex-direction:column;overflow:hidden}
.header{background:linear-gradient(135deg,#3f51b5,#1a237e);padding:12px 16px;
  display:flex;align-items:center;justify-content:space-between;flex-shrink:0}
.header h1{font-size:16px;font-weight:700;color:#fff}
.status{font-size:11px;padding:4px 10px;border-radius:20px;font-weight:600}
.status.ready{background:#10b981;color:#fff}
.status.scanning{background:#f59e0b;color:#000;animation:pulse 1.5s infinite}
@keyframes pulse{0%,100%{opacity:1}50%{opacity:.6}}
#scanner-container{flex:1;position:relative;background:#000;overflow:hidden;min-height:300px}
#reader{width:100%!important;height:100%!important}
#reader video{width:100%!important;height:100%!important;object-fit:cover!important}
#reader__scan_region{min-height:unset!important}
#reader__dashboard{position:absolute!important;bottom:0;left:0;right:0;z-index:10;
  background:rgba(15,23,42,.9)!important;padding:8px!important}
#reader__dashboard button{background:#3f51b5!important;color:#fff!important;
  border:none!important;border-radius:8px!important;padding:8px 16px!important;
  font-size:13px!important;cursor:pointer!important}
#reader__dashboard select{background:#1e293b!important;color:#fff!important;
  border:1px solid #334155!important;border-radius:6px!important;padding:6px!important}
#reader img[alt=""Info icon""]{display:none!important}
#reader__dashboard_section_csr span,#reader__dashboard_section_fsr span,
#reader__header_message{color:#94a3b8!important;font-size:12px!important}
.overlay{position:absolute;top:50%;left:50%;transform:translate(-50%,-50%);
  width:300px;height:150px;border:3px solid #3f51b5;border-radius:12px;
  pointer-events:none;z-index:5}
.corner-tl,.corner-tr,.corner-bl,.corner-br{position:absolute;width:30px;height:30px;
  border:3px solid #10b981;z-index:6;pointer-events:none}
.corner-tl{top:-2px;left:-2px;border-right:none;border-bottom:none;border-radius:12px 0 0 0}
.corner-tr{top:-2px;right:-2px;border-left:none;border-bottom:none;border-radius:0 12px 0 0}
.corner-bl{bottom:-2px;left:-2px;border-right:none;border-top:none;border-radius:0 0 0 12px}
.corner-br{bottom:-2px;right:-2px;border-left:none;border-top:none;border-radius:0 0 12px 0}
.scan-line{position:absolute;left:10px;right:10px;height:2px;background:linear-gradient(90deg,transparent,#10b981,transparent);
  animation:scanMove 2s ease-in-out infinite;z-index:6;pointer-events:none}
@keyframes scanMove{0%,100%{top:10px}50%{top:calc(100% - 12px)}}
.manual-input{flex-shrink:0;padding:10px 16px;background:#1e293b;
  display:flex;gap:8px;border-top:1px solid #334155}
.manual-input input{flex:1;padding:10px 14px;border-radius:10px;border:1px solid #334155;
  background:#0f172a;color:#f1f5f9;font-size:14px;outline:none}
.manual-input input:focus{border-color:#3f51b5}
.manual-input button{padding:10px 18px;border-radius:10px;border:none;
  background:#3f51b5;color:#fff;font-weight:700;font-size:14px;cursor:pointer}
.result-panel{flex-shrink:0;padding:8px 16px;background:#1e293b;max-height:160px;
  overflow-y:auto;display:flex;flex-direction:column;gap:6px;border-top:1px solid #334155}
.result-item{display:flex;align-items:center;gap:10px;padding:8px 12px;
  background:#0f172a;border-radius:10px;animation:slideIn .3s ease}
@keyframes slideIn{from{opacity:0;transform:translateY(10px)}to{opacity:1;transform:translateY(0)}}
.result-item.success{border-left:3px solid #10b981}
.result-item.error{border-left:3px solid #ef4444}
.result-icon{font-size:20px}
.result-info{flex:1}
.result-name{font-size:13px;font-weight:600;color:#f1f5f9}
.result-price{font-size:15px;font-weight:700;color:#10b981}
.result-barcode{font-size:10px;color:#64748b;font-family:monospace}
.counter{background:#3f51b5;color:#fff;padding:2px 8px;border-radius:12px;font-size:11px;font-weight:700}
#debugLog{font-size:10px;color:#64748b;padding:4px 16px;background:#0f172a;max-height:60px;overflow-y:auto;
  font-family:monospace;border-top:1px solid #1e293b}
</style>
</head>
<body>
<div class=""header"">
  <h1>📱 MÁY QUÉT MÃ VẠCH</h1>
  <div>
    <span class=""counter"" id=""scanCount"">0 SP</span>
    <span class=""status ready"" id=""statusBadge"">SẴN SÀNG</span>
  </div>
</div>
<div id=""scanner-container"">
  <div id=""reader""></div>
  <div class=""overlay"">
    <div class=""corner-tl""></div><div class=""corner-tr""></div>
    <div class=""corner-bl""></div><div class=""corner-br""></div>
    <div class=""scan-line""></div>
  </div>
</div>
<div class=""manual-input"">
  <input type=""text"" id=""manualCode"" placeholder=""Nhập mã vạch thủ công..."" inputmode=""numeric"">
  <button onclick=""submitManual()"">GỬI</button>
</div>
<div class=""result-panel"" id=""resultPanel"">
  <div style=""text-align:center;color:#64748b;font-size:12px"">Hướng camera vào mã vạch hoặc nhập thủ công...</div>
</div>
<div id=""debugLog""></div>
<script src=""https://unpkg.com/html5-qrcode@2.3.8/html5-qrcode.min.js""></script>
<script>
let scanCount=0,lastCode='',lastTime=0;

function log(msg){
  const el=document.getElementById('debugLog');
  el.innerHTML=new Date().toLocaleTimeString()+': '+msg+'<br>'+el.innerHTML;
  if(el.children.length>20)el.removeChild(el.lastChild);
}

const beep=(()=>{
  let ctx;
  return(ok)=>{
    try{
      if(!ctx)ctx=new(window.AudioContext||window.webkitAudioContext)();
      const o=ctx.createOscillator(),g=ctx.createGain();
      o.connect(g);g.connect(ctx.destination);o.frequency.value=ok?1200:400;
      o.type='sine';g.gain.value=0.3;o.start();o.stop(ctx.currentTime+0.15);
    }catch(e){log('Audio err: '+e);}
  };
})();

// Manual input
function submitManual(){
  const input=document.getElementById('manualCode');
  const code=input.value.trim();
  if(!code)return;
  input.value='';
  sendBarcode(code);
}
document.getElementById('manualCode').addEventListener('keypress',function(e){
  if(e.key==='Enter')submitManual();
});

// Camera scanner
const scanner=new Html5Qrcode('reader');
log('Đang khởi tạo camera...');

scanner.start(
  { facingMode: ""environment"" },
  { fps: 10, qrbox: { width: 280, height: 140 } },
  function(code){ onScan(code); },
  function(err){}
).then(()=>{
  log('✅ Camera đã mở thành công');
  // Check which camera is being used
  try{
    const videoEl=document.querySelector('#reader video');
    if(videoEl && videoEl.srcObject){
      const track=videoEl.srcObject.getVideoTracks()[0];
      if(track){
        const settings=track.getSettings();
        log('Camera: '+track.label);
        log('FacingMode: '+(settings.facingMode||'N/A'));
        log('Resolution: '+settings.width+'x'+settings.height);
      }
    }
  }catch(e){log('Info err: '+e);}
}).catch(function(e){
  log('❌ Camera lỗi: '+e);
  log('Hãy dùng ô nhập thủ công bên dưới');
});

function onScan(code){
  const now=Date.now();
  if(code===lastCode&&now-lastTime<2000)return;
  lastCode=code;lastTime=now;
  log('📷 Đã quét: '+code);
  sendBarcode(code);
}

function sendBarcode(code){
  document.getElementById('statusBadge').textContent='ĐANG GỬI...';
  document.getElementById('statusBadge').className='status scanning';
  log('📤 Gửi mã: '+code);

  fetch('/scan',{method:'POST',headers:{'Content-Type':'application/json'},
    body:JSON.stringify({barcode:code})})
  .then(function(r){return r.json();})
  .then(function(d){
    scanCount++;document.getElementById('scanCount').textContent=scanCount+' SP';
    if(d.success){beep(true);showResult(true,d.message,d.price,code);log('✅ '+d.message);}
    else{beep(false);showResult(false,d.message,'',code);log('❌ '+d.message);}
    document.getElementById('statusBadge').textContent='SẴN SÀNG';
    document.getElementById('statusBadge').className='status ready';
  }).catch(function(e){
    beep(false);showResult(false,'Lỗi kết nối: '+e,'',code);
    log('❌ Lỗi kết nối: '+e);
    document.getElementById('statusBadge').textContent='LỖI';
    document.getElementById('statusBadge').className='status error';
  });
}

function showResult(ok,msg,price,code){
  const panel=document.getElementById('resultPanel');
  const div=document.createElement('div');
  div.className='result-item '+(ok?'success':'error');
  div.innerHTML='<div class=""result-icon"">'+(ok?'✅':'❌')+'</div>'+
    '<div class=""result-info""><div class=""result-name"">'+msg+'</div>'+
    (price?'<div class=""result-price"">'+price+'</div>':'')+
    '<div class=""result-barcode"">'+code+'</div></div>';
  panel.insertBefore(div,panel.firstChild);
  while(panel.children.length>5)panel.removeChild(panel.lastChild);
}
</script>
</body></html>";
    }
}
