# AGENTS.md — Hướng dẫn cho AI/agent làm việc trên dự án này

Dự án: **TrueFlow Workspace** — app trading orderflow + option terminal dùng
nội bộ, lấy cảm hứng kiến trúc từ video TrueVision/TrTrade/The Range mà chủ
dự án cung cấp. Chỉ dùng nội bộ, không kinh doanh, không phải lời khuyên đầu tư.

## Đọc trước khi làm bất cứ việc gì
1. `STATUS.md` — đang làm tới đâu, cái gì xong, cái gì chưa, bước tiếp theo.
2. `CORE.md` — bản đồ module rút ra từ video + lộ trình.
3. `README.md` — cách chạy, kiến trúc data, cách nối Quantower/Rithmic.

## Quy tắc làm việc
- Sau mỗi thay đổi đáng kể: cập nhật `STATUS.md` (mục Đã xong + Nhật ký thay
  đổi, ghi ngày) rồi commit với message rõ ràng (vd `feat: heatmap lịch sử`).
  Đây là cách chủ dự án chuyển qua lại giữa các AI mà không mất ngữ cảnh.
- Không commit secret: API key, token, mật khẩu Rithmic/Quantower, file
  `.env`. Chỉ commit `.env.example` nếu cần mẫu.
- Chỉ dùng data chủ dự án có quyền truy cập; không viết code lách trial,
  lách giới hạn data, hay phân phối lại data của nhà cung cấp.
- Chức năng/giao diện tự dựng theo ý tưởng chung; không sao chép nguyên văn
  nội dung, hình ảnh, hay code của sản phẩm mẫu.
- Giữ app chạy được không cần build: `index.html` mở trực tiếp trong trình
  duyệt; bridge chạy bằng `node bridge/server.mjs` (Node ≥ 18, không dependency).
- Kiểm tra trước khi commit: trích JS trong `index.html` chạy `node --check`,
  và `node --check bridge/server.mjs`.

## Cấu trúc
- `index.html` — toàn bộ UI (Tổng quan / Orderflow / Option Terminal / Nhật ký)
- `bridge/server.mjs` — bridge localhost: indicator POST `/ingest`, UI nghe SSE `/events`
- `quantower/OrderflowBridgeIndicator.cs` — skeleton indicator C# đẩy data về bridge
- `CORE.md`, `STATUS.md`, `README.md` — tài liệu lõi / trạng thái / hướng dẫn
