# VIDEO-6-BUOC.md — Phân tích video hướng dẫn 68 giây (2026-12-22)

Nguồn: chủ dự án gửi video cho một AI khác phân tích (trích frame + OCR chữ
trên màn hình, không có speech-to-text) rồi chuyển bản phân tích về đây để
lưu vào dự án. Đây là video *hướng dẫn cách làm*, khác video workspace
nhiều module đã dùng để viết `CORE.md`.

## Lõi: 6 bước

1. **Data L2** — Rithmic Level 2: depth + trade futures realtime
   (ladder ví dụ 21486.50 → 21485.00).
2. **Indicator** — viết 1 indicator cho platform (ATAS · MotiveWave ·
   Quantower · Sierra Chart) nhận data và đẩy về máy local.
3. **Dựng sườn** — dùng REA tham khảo cách app mẫu dựng giao diện,
   AI dựng lại khung UI riêng.
4. **Logic** — theo docs của platform hoặc logic riêng:
   `delta = ask - bid`, `if (delta > ngưỡng) highlight()`.
5. **Data option** — realtime tốn tiền; trial 7 ngày; Unusual Whales;
   Option API ~78$; Quantower FREE.
6. **Ráp lại** — nối data → indicator → logic → UI, chạy thật.

Sơ đồ data: `Rithmic L2 → platform → indicator → localhost → UI riêng`.
Ý chính: indicator là nơi tính toán, UI chỉ hiển thị, data đi thẳng về local.

## Đường "free" và chi phí

- Rithmic L2: trial, chỉ chạy trên Windows.
- Quantower FREE (qua AMP): tự build indicator/plugin/strategy bằng C#.
- QQQ/SPY/VIX/SPX: lấy từ crypto (vd `SPYUSDT` bám giá ETF),
  đối chiếu TradingView/Databento.
- Options: Unusual Whales trial 7 ngày kèm toolkit backtest + 2 năm data;
  API rẻ hơn ~78$ (nhãn −20%).
- AI code (Antigravity/Codex/Claude) + skills để tiết kiệm token;
  tổng ~20$/tháng theo video.
- Thành quả video khoe: orderflow plan, volume profile, footprint,
  options, heatmap, 121+ indicator.
- Cảnh báo trong video: dùng nội bộ, không kinh doanh,
  không phải lời khuyên đầu tư.

## Đối chiếu với trueflow-workspace

Kiến trúc dự án đang đi đúng hướng video: bridge localhost
(`bridge/server.mjs`) + indicator C# Quantower
(`quantower/OrderflowBridgeIndicator.cs`) + UI riêng + logic
delta/CVD/imbalance. Điểm video bổ sung rõ nhất là *kinh tế của data*
ở trên. Ba chỗ còn trống:

1. Data futures thật — cần Quantower + tài khoản Rithmic của chủ dự án.
2. Option API thật — cần chủ dự án chọn nguồn/ngân sách.
3. Chốt 1 UI variant trong `ui-variants/` (A/B/C) làm giao diện chính.

Lưu ý kỹ thuật: hiện UI tự tính footprint/delta từ trade thô; theo video,
về lâu dài nên chuyển phần tính toán nặng sang indicator/bridge và để UI
chỉ hiển thị, nhất là khi data L2 thật có tần suất cao.
