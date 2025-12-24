using Microsoft.Web.WebView2.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http; 
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Map
{
    public partial class LoTrinh : Form
    {
        // ======================= 1. KHAI BÁO BIẾN =======================

        // [TỐI ƯU] Dùng 1 HttpClient duy nhất cho toàn bộ ứng dụng để tăng tốc
        private static readonly HttpClient httpClient = new HttpClient();

        private List<string> selectedDestinations = new List<string>();

        private const string StartNodeId = "Kho hàng";
        private const double StartLat = 10.761470397204876;
        private const double StartLng = 106.68219181024388;

        private Dictionary<string, (double Lat, double Lng)> PointCoordinates = new Dictionary<string, (double, double)>
        {
            { StartNodeId, (StartLat, StartLng) },
            { "Đại học Sư phạm cơ sở LVS", (10.7865, 106.6806) },
            { "Đại học Sư phạm cơ sở LLQ", (10.7718, 106.6443) },
            { "Jollibee Trần Hưng Đạo", (10.7566, 106.6849) },
            { "Dinh độc lập", (10.7772, 106.6953) },
            { "Bảo tàng Hồ Chí Minh", (10.7682, 106.7068) }
        };

        private Dictionary<string, string> _nameMapping = new Dictionary<string, string>();
        private List<PointData> selectedMapDestinations = new List<PointData>();

        private class PointData
        {
            public string Name { get; set; }
            public double Lat { get; set; }
            public double Lng { get; set; }
        }

        private class Route
        {
            public double Distance { get; set; }
            public double Duration { get; set; }
        }

        // Cache lưu kết quả để không phải gọi lại API cho những đoạn đường đã tính
        private Dictionary<string, Dictionary<string, Route>> routeCache = new Dictionary<string, Dictionary<string, Route>>();

        public class Edge
        {
            public string TargetNodeName { get; set; }
            public double Weight { get; set; }
        }

        public class DijkstraResult
        {
            public double Distance { get; set; }
            public string PreviousNodeName { get; set; }
            public bool Visited { get; set; }
        }

        private Dictionary<string, List<Edge>> graph = new Dictionary<string, List<Edge>>();

        // ======================= 2. KHỞI TẠO FORM =======================

        public LoTrinh()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.Form1_Load);
            this.clbDiemDen.ItemCheck += clbDiemDen_ItemCheck;
            LoadDiemDenCoDinh();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                await webView2.EnsureCoreWebView2Async(null);
                webView2.WebMessageReceived += WebView2_WebMessageReceived;

                string mapPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BuildMap.html");
                if (!File.Exists(mapPath))
                {
                    string backup = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\BuildMap.html"));
                    if (File.Exists(backup)) mapPath = backup;
                }
                if (File.Exists(mapPath)) webView2.Source = new Uri(mapPath);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khởi tạo: " + ex.Message); }
        }

        // ======================= 3. XỬ LÝ TÊN NGẮN (DYNAMIC) =======================

        private void CapNhatHeThongTenNgan(List<PointData> activePoints)
        {
            _nameMapping.Clear();
            char kyTuHienTai = 'A';

            foreach (var p in activePoints)
            {
                if (p.Name == StartNodeId) _nameMapping[p.Name] = "Kho";
                else
                {
                    _nameMapping[p.Name] = kyTuHienTai.ToString();
                    kyTuHienTai++;
                }
            }
        }

        private string GetShortName(string fullName)
        {
            if (_nameMapping.ContainsKey(fullName)) return _nameMapping[fullName];
            return fullName;
        }

        // ======================= 4. LOGIC MAP & CHECKBOX =======================

        private async Task RunScriptAsync(string script)
        {
            if (webView2 != null && webView2.CoreWebView2 != null)
                await webView2.ExecuteScriptAsync(script);
        }

        private void LoadDiemDenCoDinh()
        {
            clbDiemDen.Items.Clear();
            foreach (var key in PointCoordinates.Keys)
            {
                if (key != StartNodeId) clbDiemDen.Items.Add(key, false);
            }
        }

        private async void clbDiemDen_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            string itemName = clbDiemDen.Items[e.Index].ToString();
            bool isChecked = (e.NewValue == CheckState.Checked);

            if (isChecked)
            {
                if (!selectedDestinations.Contains(itemName)) selectedDestinations.Add(itemName);
            }
            else
            {
                if (selectedDestinations.Contains(itemName)) selectedDestinations.Remove(itemName);
            }

            if (PointCoordinates.TryGetValue(itemName, out var coords))
            {
                string script = $"ToggleDestinationMarker('{itemName}', {coords.Lat}, {coords.Lng}, {isChecked.ToString().ToLower()});";
                await RunScriptAsync(script);
            }
        }

        // ======================= 5. XÂY DỰNG ĐỒ THỊ (SONG SONG HÓA) =======================

        // Hàm lấy dữ liệu từ API
        private async Task<Route> GetActualRouteInfo(PointData p1, PointData p2)
        {
            // Kiểm tra Cache trước
            if (routeCache.ContainsKey(p1.Name) && routeCache[p1.Name].ContainsKey(p2.Name))
                return routeCache[p1.Name][p2.Name];

            string coords = $"{p1.Lng},{p1.Lat};{p2.Lng},{p2.Lat}";
            string url = $"https://router.project-osrm.org/route/v1/driving/{coords}?overview=false";

            try
            {
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();

                using (JsonDocument document = JsonDocument.Parse(json))
                {
                    var routeElement = document.RootElement.GetProperty("routes").EnumerateArray().FirstOrDefault();
                    if (routeElement.ValueKind != JsonValueKind.Undefined)
                    {
                        var result = new Route
                        {
                            Distance = routeElement.GetProperty("distance").GetDouble(),
                            Duration = routeElement.GetProperty("duration").GetDouble()
                        };

                        // Lưu vào Cache
                        if (!routeCache.ContainsKey(p1.Name)) routeCache[p1.Name] = new Dictionary<string, Route>();
                        routeCache[p1.Name][p2.Name] = result;

                        if (!routeCache.ContainsKey(p2.Name)) routeCache[p2.Name] = new Dictionary<string, Route>();
                        routeCache[p2.Name][p1.Name] = result;

                        return result;
                    }
                }
            }
            catch { }

            // Fallback nếu mất mạng: Dùng đường chim bay tạm thời
            double haversineDist = CalculateHaversineDistance(p1.Lat, p1.Lng, p2.Lat, p2.Lng) * 1000;
            return new Route { Distance = haversineDist, Duration = haversineDist / 8.33 };
        }

        // [QUAN TRỌNG] Hàm xây dựng đồ thị chạy Song Song (Parallel)
        private async Task BuildDeliveryGraph(List<PointData> allPoints)
        {
            graph.Clear();
            this.Text = "Đang lấy dữ liệu giao thông thực tế...";

            // Khởi tạo các đỉnh trong đồ thị
            foreach (var p in allPoints)
            {
                if (!graph.ContainsKey(p.Name)) graph[p.Name] = new List<Edge>();
            }

            // Danh sách các tác vụ (Task) cần chạy
            var tasks = new List<Task<(string p1Name, string p2Name, double dist)>>();

            for (int i = 0; i < allPoints.Count; i++)
            {
                for (int j = i + 1; j < allPoints.Count; j++)
                {
                    var p1 = allPoints[i];
                    var p2 = allPoints[j];

                    // Tạo Task nhưng chưa await ngay (để nó chạy ngầm)
                    tasks.Add(Task.Run(async () =>
                    {
                        var route = await GetActualRouteInfo(p1, p2);
                        return (p1.Name, p2.Name, route.Distance);
                    }));
                }
            }

            // Đợi tất cả các Task hoàn thành cùng lúc (Parallel)
            var results = await Task.WhenAll(tasks);

            // Gán kết quả vào đồ thị
            foreach (var res in results)
            {
                graph[res.p1Name].Add(new Edge { TargetNodeName = res.p2Name, Weight = res.dist });
                graph[res.p2Name].Add(new Edge { TargetNodeName = res.p1Name, Weight = res.dist });
            }

            this.Text = "Đã hoàn thành.";
        }

        private double CalculateHaversineDistance(double lat1, double lng1, double lat2, double lng2)
        {
            var R = 6371;
            var dLat = (lat2 - lat1) * (Math.PI / 180);
            var dLng = (lng2 - lng1) * (Math.PI / 180);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) + Math.Cos(lat1 * (Math.PI / 180)) * Math.Cos(lat2 * (Math.PI / 180)) * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        // ======================= 6. DIJKSTRA =======================

        public Dictionary<string, DijkstraResult> FindShortestPaths(string startNodeName, Dictionary<string, List<Edge>> graph, DataGridView dgv, double baseDistance, List<string> visitedNodes)
        {
            var results = new Dictionary<string, DijkstraResult>();
            var allNodes = graph.Keys.ToList();

            if (dgv != null && dgv.Columns.Count == 0)
            {
                dgv.Columns.Add("StepNode", "Vị trí đang xét");
                foreach (var node in allNodes) dgv.Columns.Add(node, GetShortName(node));
            }

            foreach (var name in allNodes)
                results[name] = new DijkstraResult { Distance = double.PositiveInfinity, PreviousNodeName = null, Visited = visitedNodes.Contains(name) };

            // Cập nhật các điểm kề từ điểm hiện tại
            if (graph.TryGetValue(startNodeName, out var edges))
            {
                foreach (var edge in edges)
                {
                    if (visitedNodes.Contains(edge.TargetNodeName)) continue;
                    results[edge.TargetNodeName].Distance = edge.Weight;
                    results[edge.TargetNodeName].PreviousNodeName = startNodeName;
                }
            }

            // Ghi đúng 1 dòng duy nhất cho chặng này
            if (dgv != null) LogDijkstraStep(dgv, results, allNodes, startNodeName, baseDistance);

            return results;
        }

        private void LogDijkstraStep(DataGridView dgv, Dictionary<string, DijkstraResult> results, List<string> allNodes, string currentNodeName, double baseDistance)
        {
            int rowIndex = dgv.Rows.Add();
            dgv.Rows[rowIndex].Cells[0].Value = GetShortName(currentNodeName);

            foreach (var node in allNodes)
            {
                if (!dgv.Columns.Contains(node)) continue;
                var info = results[node];

                // Nếu điểm này nằm trong danh sách đã đi qua thì gạch ngang luôn
                if (info.Visited || node == currentNodeName)
                {
                    dgv.Rows[rowIndex].Cells[node].Value = "-";
                }
                else
                {
                    double displayDist = double.IsPositiveInfinity(info.Distance) ? info.Distance : info.Distance + baseDistance;
                    string distStr = double.IsPositiveInfinity(displayDist) ? "∞" : Math.Round(displayDist, 0).ToString();
                    string preStr = (info.PreviousNodeName != null) ? GetShortName(info.PreviousNodeName) : "-";

                    dgv.Rows[rowIndex].Cells[node].Value = $"({distStr}, {preStr})";
                }
            }
        }

        // ======================= 7. TÌM ĐƯỜNG TSP =======================

        private List<PointData> FindOptimalRoute_NearestNeighbor_UsingGraph(PointData start, List<PointData> dests)
        {
            var sortedRoute = new List<PointData>();
            var remaining = new List<PointData>(dests);
            var visitedNames = new List<string> { start.Name }; // Lưu danh sách điểm đã đi qua
            var current = start;
            double accumulatedDistance = 0;

            if (dgvDijkstra != null) { dgvDijkstra.Rows.Clear(); dgvDijkstra.Columns.Clear(); }

            while (remaining.Count > 0)
            {
                PointData nearest = null;
                double minDistance = double.MaxValue;

                // Truyền visitedNames vào để hàm biết chỗ nào cần gạch ngang
                var dijkstraResults = FindShortestPaths(current.Name, graph, dgvDijkstra, accumulatedDistance, visitedNames);

                foreach (var next in remaining)
                {
                    if (dijkstraResults.TryGetValue(next.Name, out var result))
                    {
                        if (result.Distance < minDistance) { minDistance = result.Distance; nearest = next; }
                    }
                }

                if (nearest != null)
                {
                    accumulatedDistance += minDistance;
                    sortedRoute.Add(nearest);
                    remaining.Remove(nearest);
                    visitedNames.Add(nearest.Name); // Đánh dấu đã qua điểm này
                    current = nearest;
                }
                else break;
            }
            return sortedRoute;
        }

        // ======================= 8. SỰ KIỆN NÚT BẤM =======================

        private async void btnTimDuong_Click(object sender, EventArgs e)
        {
            var startNode = new PointData { Name = StartNodeId, Lat = StartLat, Lng = StartLng };
            var destinations = new List<PointData>();

            foreach (var name in selectedDestinations)
            {
                if (PointCoordinates.TryGetValue(name, out var coords))
                    destinations.Add(new PointData { Name = name, Lat = coords.Lat, Lng = coords.Lng });
            }
            destinations.AddRange(selectedMapDestinations);

            if (destinations.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 điểm đến!");
                return;
            }

            var allPoints = new List<PointData> { startNode };
            allPoints.AddRange(destinations);

            CapNhatHeThongTenNgan(allPoints);

            this.Cursor = Cursors.WaitCursor;

            // [CÓ AWAIT] Vì giờ là gọi API thật nên phải await
            await BuildDeliveryGraph(allPoints);

            List<PointData> bestRouteDestinations = FindOptimalRoute_NearestNeighbor_UsingGraph(startNode, destinations);
            this.Cursor = Cursors.Default;

            var finalRoute = new List<PointData> { startNode };
            finalRoute.AddRange(bestRouteDestinations);

            string routeText = "Lộ trình tối ưu nhất:\n";
            for (int i = 0; i < finalRoute.Count; i++)
            {
                string shortName = GetShortName(finalRoute[i].Name);
                if (i == 0) routeText += $"[Xuất phát]: {finalRoute[i].Name} ({shortName})\n    ↓\n";
                else
                {
                    routeText += $"{i}. {finalRoute[i].Name} ({shortName})";
                    if (i < finalRoute.Count - 1) routeText += "\n    ↓\n";
                }
            }
            if (lblThuTuDi != null) lblThuTuDi.Text = routeText;

            try
            {
                var jsonList = finalRoute.Select(p => new { Name = p.Name, Lat = p.Lat, Lng = p.Lng }).ToList();
                string json = JsonSerializer.Serialize(jsonList);
                await webView2.ExecuteScriptAsync($"HienThiLichTrinhTSP({json});");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi gửi lệnh vẽ đường: " + ex.Message); }
        }

        private async void btnChonTrenMap_Click(object sender, EventArgs e)
        {
            selectedMapDestinations.Clear();
            await RunScriptAsync("EnableMapSelection(true);");
            MessageBox.Show("Hãy click chuột trái lên bản đồ.\nSau đó bấm 'Tìm Đường'.", "Hướng dẫn");
        }

        private async void btnHuyChon_Click(object sender, EventArgs e)
        {
            await RunScriptAsync("DisableMapSelection();");
            MessageBox.Show("Đã hủy chế độ chọn điểm.");
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (QuangDuong != null) QuangDuong.Text = "";
            if (ThoiGian != null) ThoiGian.Text = "";
            if (lblThuTuDi != null) lblThuTuDi.Text = "";
            if (dgvDijkstra != null) { dgvDijkstra.Rows.Clear(); dgvDijkstra.Columns.Clear(); }

            selectedMapDestinations.Clear();
            selectedDestinations.Clear();
            _nameMapping.Clear();

            for (int i = 0; i < clbDiemDen.Items.Count; i++) clbDiemDen.SetItemChecked(i, false);
            await RunScriptAsync("clearMap();");
        }

        // ======================= 9. XỬ LÝ MESSAGE =======================
        public class MapMessage
        {
            public string action { get; set; }
            public double latitude { get; set; }
            public double longitude { get; set; }
            public string name { get; set; }
            public double distance { get; set; }
            public double duration { get; set; }
        }

        private void WebView2_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e) 
        {
            string json = e.TryGetWebMessageAsString(); 
            this.Invoke((Action)(() =>
            {
                try
                {
                    var message = JsonSerializer.Deserialize<MapMessage>(json);
                    if (message == null) return;

                    if (message.action == "DestinationSelected") 
                    {
                        bool isDuplicate = selectedMapDestinations.Any(p => p.Name == message.name); 
                        if (!isDuplicate) 
                        {
                            selectedMapDestinations.Add(new PointData { Lat = message.latitude, Lng = message.longitude, Name = message.name });
                        }
                    }                    
                    else if (message.distance > 0) 
                    {
                        if (QuangDuong != null) QuangDuong.Text = Math.Round(message.distance / 1000, 2) + " km";
                        if (ThoiGian != null) ThoiGian.Text = Math.Round(message.duration / 60, 0) + " phút"; 
                    }
                }
                catch { } 
            }));
        }

        private void clbDiemDen_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }

        private void webView2_Click(object sender, EventArgs e)
        {

        }
    }
}