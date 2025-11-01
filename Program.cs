// ============================================================================
// 🐕 HAYVAN TESPİT SİSTEMİ - YOLOv4-Tiny
// OpenCV DNN | 80 Nesne Tanıma (Köpek, Kedi, Kuş, At, vs.)
// macOS (Apple M çip) uyumlu .NET 8.0
// ============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;
using OpenCvSharp.Dnn;

namespace NesneTanimaOpenCV
{
    class ProgramYOLO
    {
        private static Net? _net;
        private static string[]? _classNames;
        private static readonly Scalar[] Colors = GenerateColors(80);

        static void Main(string[] args)
        {
            try
            {
                ShowBanner();
                
                // Model yükle
                Console.WriteLine("📥 YOLO modeli yükleniyor...");
                _net = CvDnn.ReadNetFromDarknet("yolov4-tiny.cfg", "yolov4-tiny.weights");
                if (_net == null) throw new Exception("Model yüklenemedi!");
                _net.SetPreferableBackend(Backend.OPENCV);
                _net.SetPreferableTarget(Target.CPU);
                
                // Sınıf isimlerini yükle
                _classNames = File.ReadAllLines("coco.names");
                if (_classNames == null || _classNames.Length == 0) throw new Exception("Sınıf isimleri yüklenemedi!");
                Console.WriteLine($"✅ {_classNames.Length} sınıf yüklendi!");
                
                // Kamerayı aç
                Console.WriteLine("📸 Kamera açılıyor...");
                using var capture = new VideoCapture(0);
                if (!capture.IsOpened())
                {
                    Console.WriteLine("❌ Kamera açılamadı!");
                    return;
                }
                
                Console.WriteLine("✅ Kamera hazır!");
                Console.WriteLine("\n🎯 Hayvan tespiti başladı! (ESC ile çık)\n");
                
                using var frame = new Mat();
                var sw = new System.Diagnostics.Stopwatch();
                
                while (true)
                {
                    sw.Restart();
                    capture.Read(frame);
                    if (frame.Empty()) break;
                    
                    // Nesne tespiti
                    var detections = DetectObjects(frame);
                    
                    // Sonuçları çiz
                    DrawDetections(frame, detections);
                    
                    // FPS göster
                    var fps = 1000.0 / sw.ElapsedMilliseconds;
                    Cv2.PutText(frame, $"FPS: {fps:F1}", new Point(10, 30),
                        HersheyFonts.HersheySimplex, 0.7, Scalar.LimeGreen, 2);
                    
                    // Göster
                    Cv2.ImShow("🐕 HAYVAN TESPİTİ - YOLO", frame);
                    
                    if (Cv2.WaitKey(1) == 27) break; // ESC
                }
                
                Cv2.DestroyAllWindows();
                Console.WriteLine("\n✅ Program sonlandı!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ HATA: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
            }
        }

        private static List<Detection> DetectObjects(Mat frame)
        {
            var detections = new List<Detection>();
            
            // Blob oluştur
            var blob = CvDnn.BlobFromImage(frame, 1 / 255.0, new Size(416, 416),
                new Scalar(), true, false);
            
            _net!.SetInput(blob);
            
            // Çıkış katmanlarını al
            var outNames = _net!.GetUnconnectedOutLayersNames();
            if (outNames == null || outNames.Length == 0) return detections;
            var outs = outNames.Select(_ => new Mat()).ToArray();
            
            _net.Forward(outs, outNames);
            
            // Sonuçları işle
            foreach (var output in outs)
            {
                for (int i = 0; i < output.Rows; i++)
                {
                    var confidence = output.At<float>(i, 4);
                    if (confidence > 0.5)
                    {
                        // En yüksek olasılıklı sınıfı bul
                        var scores = new float[_classNames!.Length];
                        for (int j = 0; j < scores.Length; j++)
                        {
                            scores[j] = output.At<float>(i, 5 + j);
                        }
                        
                        var maxScore = scores.Max();
                        var classId = Array.IndexOf(scores, maxScore);
                        
                        if (maxScore > 0.5)
                        {
                            var centerX = (int)(output.At<float>(i, 0) * frame.Width);
                            var centerY = (int)(output.At<float>(i, 1) * frame.Height);
                            var width = (int)(output.At<float>(i, 2) * frame.Width);
                            var height = (int)(output.At<float>(i, 3) * frame.Height);
                            
                            var x = centerX - width / 2;
                            var y = centerY - height / 2;
                            
                            detections.Add(new Detection
                            {
                                ClassId = classId,
                                Confidence = maxScore,
                                Box = new Rect(x, y, width, height)
                            });
                        }
                    }
                }
            }
            
            // NMS uygula
            var boxes = detections.Select(d => d.Box).ToArray();
            var confidences = detections.Select(d => d.Confidence).ToArray();
            int[] indices;
            CvDnn.NMSBoxes(boxes, confidences, 0.5f, 0.4f, out indices);
            
            return indices.Select(i => detections[i]).ToList();
        }

        private static void DrawDetections(Mat frame, List<Detection> detections)
        {
            foreach (var detection in detections)
            {
                var box = detection.Box;
                var label = $"{_classNames![detection.ClassId]}: {detection.Confidence:P0}";
                var color = Colors[detection.ClassId % Colors.Length];
                
                // Kutu çiz
                Cv2.Rectangle(frame, box, color, 2);
                
                // Etiket arkaplanı
                var labelSize = Cv2.GetTextSize(label, HersheyFonts.HersheySimplex, 0.6, 1, out var baseline);
                var labelRect = new Rect(box.X, box.Y - labelSize.Height - 10, labelSize.Width + 10, labelSize.Height + 10);
                Cv2.Rectangle(frame, labelRect, color, Cv2.FILLED);
                
                // Etiket yazısı
                Cv2.PutText(frame, label, new Point(box.X + 5, box.Y - 5),
                    HersheyFonts.HersheySimplex, 0.6, Scalar.White, 1);
            }
        }

        private static void ShowBanner()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                                              ║");
            Console.WriteLine("║         🐕 HAYVAN TESPİT SİSTEMİ - YOLO 🐈               ║");
            Console.WriteLine("║                                                              ║");
            Console.WriteLine("║    OpenCV DNN | YOLOv4-Tiny | 80 Nesne Sınıfı              ║");
            Console.WriteLine("║    Köpek • Kedi • Kuş • At • Koyun • İnek • ...            ║");
            Console.WriteLine("║              Clean Code | .NET 8.0                          ║");
            Console.WriteLine("║                                                              ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        private static Scalar[] GenerateColors(int count)
        {
            var colors = new Scalar[count];
            var random = new Random(42);
            for (int i = 0; i < count; i++)
            {
                colors[i] = new Scalar(
                    random.Next(50, 255),
                    random.Next(50, 255),
                    random.Next(50, 255));
            }
            return colors;
        }
    }

    class Detection
    {
        public int ClassId { get; set; }
        public float Confidence { get; set; }
        public Rect Box { get; set; }
    }
}

