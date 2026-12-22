# STATUS.md — Trạng thái dự án

Cập nhật lần cuối: 2026-12-22
Repo: https://github.com/nguyenpro682008/trueflow-workspace (public, theo lựa chọn của chủ dự án)

## Mục tiêu
Workspace trading nội bộ gồm: Tổng quan thị trường, Orderflow (footprint /
volume profile / DOM), Option Terminal (gamma levels QQQ/SPY chiếu sang
NQ/ES), Replay, Backtest, Nhật ký. Kiến trúc chi tiết: `CORE.md`.

## Đã xong
- [x] Cài REA 7.2.0 (morluto/rea) để tham khảo cấu trúc app mẫu khi cần
      (máy của Muse: `~/.local/bin/rea`, mã nguồn `~/workspace/tools/rea`;
      decompiler Hopper/Ghidra/IDA/JADX chưa cấu hình).
- [x] MVP Orderflow: footprint bid×ask, imbalance ≥3:1, delta/CVD,
      volume profile POC/VAH/VAL, DOM Level 2, large trades, orderflow plan.
- [x] 3 nguồn data: Demo (mô phỏng), Live Binance (public, crypto),
      Bridge localhost (futures qua indicator).
- [x] Bridge localhost `bridge/server.mjs` (POST /ingest → SSE /events),
      đã test nhận trade mẫu thành công.
- [x] Skeleton indicator Quantower C# (`quantower/`) đẩy trade/depth về bridge.
- [x] Preset tick futures: NQ/MNQ/ES/MES 0.25, CL 0.01, GC 0.10.
- [x] Workspace v2 — 4 tab: Tổng quan / Orderflow / Option Terminal
      (trade plan gamma, GEX strike profile, term structure, net drift) /
      Nhật ký (localStorage, win rate, PnL).
- [x] `CORE.md`: bản đồ module + lộ trình rút ra từ video thứ hai.
- [x] Phân tích REA 2 app tham khảo chủ dự án cung cấp (OpenMarket Linux
      .deb 0.1.11, TradingView .msix 3.5.1) → `UI-REFERENCE.md`.
      Bản macOS của OpenMarket không cần thêm (cùng lõi Electron/UI web).
- [x] Sườn UI v3: thanh phiên Asia/London/NY/Daily, toolbar vẽ bên trái,
      modal Indicators (10 lớp bật/tắt, lưu local), thanh Replay demo.
- [x] `frame.html`: khung sạch làm lại theo ảnh TradingView/OpenMarket
      chủ dự án gửi — 1 thanh trên, toolbar trái, watchlist phải, rail,
      thanh dưới, chart trống (chưa nến). Chờ chủ dự án duyệt khung.
- [x] Vỏ ngoài UI v5 (làm từ ngoài vào trong, theo ý chủ dự án): topbar
      tìm symbol/alert/lưu layout/settings/toàn màn hình, TF pills,
      toolbar vẽ 18 công cụ, sidebar phải 10 panel + watchlist drawer,
      thanh dưới khoảng thời gian + đồng hồ VN + Log/Auto/đi tới ngày,
      hộp thoại symbol/alert/settings/loại chart/layout.
- [x] Sườn UI v4: nền heatmap thanh khoản + liquidity wall, bong bóng
      lệnh lớn, dải CVD, tape strip, 3 chế độ chart (phím 1/2/3, I).
      Tham khảo chart mã nguồn mở GitHub, ghi trong `UI-REFERENCE.md`.
- [x] `VIDEO-6-BUOC.md`: phân tích video hướng dẫn 68s (6 bước + kinh tế
      của data: Rithmic trial, Quantower FREE, crypto proxy, option API).
- [x] 3 bản giao diện để chủ dự án lựa chọn trong `ui-variants/`:
      A Heatmap Terminal, B Modern Minimal, C Workspace Grid
      (tham khảo phong cách chart trading trên GitHub).

## Đang chờ / chưa làm
- [ ] Data futures thật: cần Quantower + tài khoản Rithmic của chủ dự án;
      nối event thật vào skeleton C# theo phiên bản Quantower đang dùng.
- [ ] Data options thật: cần API key (Unusual Whales / Quanted Options…);
      thay `genOptions()` trong `index.html` bằng API thật.
- [ ] Thẻ thị trường Tổng quan + Option Terminal hiện là **demo data**.
- [ ] Lưu trữ phiên (SQLite) → Replay + heatmap lịch sử kiểu Bookmap.
- [ ] Gamma mapping QQQ→NQ, SPY→ES; trade plan tự động theo mức gamma.
- [ ] Backtest / option calculator; thư viện indicator; extension TradingView.

## Bước tiếp theo (chủ dự án chọn 1)
1. Nối data thật Quantower/Rithmic + options API, hoặc
2. Làm Replay + heatmap lịch sử trước, hoặc
3. Làm gamma mapping QQQ→NQ, SPY→ES.

## Nhật ký thay đổi
- 2026-12-22: Khởi tạo dự án. MVP orderflow + bridge + indicator skeleton.
- 2026-12-22: Thêm preset tick futures, test lại bridge với trade NQ mẫu.
- 2026-12-22: Phân tích video workspace đầy đủ → `CORE.md`; nâng cấp
  workspace v2 (Tổng quan / Option Terminal / Nhật ký).
- 2026-12-22: Thêm `AGENTS.md` + `STATUS.md`, đưa dự án lên GitHub để
  làm việc tiếp bằng bất kỳ AI nào.
- 2026-12-22: REA phân tích OpenMarket + TradingView; dựng sườn UI v3.
- 2026-12-22: Dựng 3 bản giao diện A/B/C trong `ui-variants/` để lựa chọn.
- 2026-12-22: Lưu phân tích video 6 bước vào `VIDEO-6-BUOC.md`.
- 2026-12-22: Bỏ hướng DeepSeek (lỗi toolCallId), tiếp tục tại Muse;
  dựng sườn UI v4 theo chart mã nguồn mở trên GitHub.
- 2026-12-22: Chủ dự án chốt hướng làm từ ngoài vào trong — vỏ giao diện
  đầy đủ tính năng kiểu TradingView/OpenMarket trước, phần nến/data sau.
  Dựng vỏ ngoài UI v5.
