# ONE EYE GOD hand control, Iron Man style. Webcam + MediaPipe hand landmarks (21 points per hand),
# geometric gesture rules over the landmarks - the same approach as the open hand-mouse projects
# (mrinaldas2514/ai-virtual-mouse, skgtheking/hand_mouse, both MIT), written for ONE EYE GOD.
#   index finger up        -> cursor follows it
#   thumb+index pinch      -> click; hold the pinch = drag, open = drop
#   thumb+middle pinch     -> right click
#   index+middle up (V)    -> scroll: move the hand up/down
#   fist                   -> pause (cursor stops, nothing fires)
# A small preview window always shows the camera and the hand, so it is never a secret.
# Usage: gesture.py run | gesture.py snapshot <file.jpg>
import os, sys, time, math, urllib.request

MODEL_URL = "https://storage.googleapis.com/mediapipe-models/hand_landmarker/hand_landmarker/float16/1/hand_landmarker.task"

def model_path():
    home = os.path.join(os.path.expanduser("~"), ".one-eye-god-gesture")
    os.makedirs(home, exist_ok=True)
    p = os.path.join(home, "hand_landmarker.task")
    if not os.path.exists(p):
        print("downloading hand model", flush=True)
        urllib.request.urlretrieve(MODEL_URL, p)
    return p

def snapshot(path):
    import cv2
    cap = cv2.VideoCapture(0, cv2.CAP_DSHOW)
    if not cap.isOpened():
        print("NO_CAMERA"); return 2  # missing, privacy-blocked, or busy; the core tells the owner all three and opens camera privacy settings
    ok, frame = False, None
    for _ in range(12):
        ok, frame = cap.read()
        if ok:
            break
        time.sleep(0.1)
    cap.release()
    if not ok:
        print("NO_FRAME"); return 2
    cv2.imwrite(path, frame)
    print("OK", path)
    return 0

def run():
    import cv2, ctypes
    import mediapipe as mp
    from mediapipe.tasks import python as mp_python
    from mediapipe.tasks.python import vision

    user32 = ctypes.windll.user32
    user32.SetProcessDpiAwarenessContext(ctypes.c_void_p(-4))
    vx, vy = user32.GetSystemMetrics(76), user32.GetSystemMetrics(77)
    vw, vh = user32.GetSystemMetrics(78), user32.GetSystemMetrics(79)

    def mouse(flags, x=0, y=0, data=0):
        class MI(ctypes.Structure):
            _fields_ = [("dx", ctypes.c_long), ("dy", ctypes.c_long), ("mouseData", ctypes.c_ulong),
                        ("dwFlags", ctypes.c_ulong), ("time", ctypes.c_ulong), ("dwExtraInfo", ctypes.POINTER(ctypes.c_ulong))]
        class IN(ctypes.Structure):
            _fields_ = [("type", ctypes.c_ulong), ("mi", MI)]
        ax = int(((x - vx) * 65536) / max(1, vw)); ay = int(((y - vy) * 65536) / max(1, vh))
        inp = IN(0, MI(ax, ay, data, flags, 0, None))
        user32.SendInput(1, ctypes.byref(inp), ctypes.sizeof(inp))

    MOVE, LDOWN, LUP, RDOWN, RUP, WHEEL, ABS = 0x0001, 0x0002, 0x0004, 0x0008, 0x0010, 0x0800, 0xC000

    opts = vision.HandLandmarkerOptions(
        base_options=mp_python.BaseOptions(model_asset_path=model_path()),
        running_mode=vision.RunningMode.VIDEO, num_hands=1,
        min_hand_detection_confidence=0.6, min_tracking_confidence=0.6)
    landmarker = vision.HandLandmarker.create_from_options(opts)

    cap = cv2.VideoCapture(0, cv2.CAP_DSHOW)
    if not cap.isOpened():
        print("NO_CAMERA", flush=True); return 2
    cap.set(cv2.CAP_PROP_FRAME_WIDTH, 960); cap.set(cv2.CAP_PROP_FRAME_HEIGHT, 540)
    print("GESTURE_ON", flush=True)

    cx, cy = vx + vw // 2, vy + vh // 2
    pinch = rpinch = False
    pinch_at = 0.0
    dragging = False
    last_scroll_y = None
    last_click = 0.0
    t0 = time.time()

    def dist(a, b):
        return math.hypot(a.x - b.x, a.y - b.y)

    while True:
        ok, frame = cap.read()
        if not ok:
            time.sleep(0.05); continue
        frame = cv2.flip(frame, 1)
        rgb = cv2.cvtColor(frame, cv2.COLOR_BGR2RGB)
        img = mp.Image(image_format=mp.ImageFormat.SRGB, data=rgb)
        res = landmarker.detect_for_video(img, int((time.time() - t0) * 1000))
        label = "hand dikhao"
        if res.hand_landmarks:
            lm = res.hand_landmarks[0]
            h, w = frame.shape[:2]
            for p in lm:
                cv2.circle(frame, (int(p.x * w), int(p.y * h)), 3, (0, 0, 255), -1)
            wrist, thumb, index, middle, ring, pinky = lm[0], lm[4], lm[8], lm[12], lm[16], lm[20]
            def up(tip, pip):
                return tip.y < pip.y - 0.02
            index_up = up(index, lm[6]); middle_up = up(middle, lm[10])
            ring_up = up(ring, lm[14]); pinky_up = up(pinky, lm[18])
            fist = not (index_up or middle_up or ring_up or pinky_up)
            hand_size = max(0.05, dist(wrist, lm[9]))
            p_now = dist(thumb, index) < 0.38 * hand_size
            rp_now = dist(thumb, middle) < 0.38 * hand_size and not p_now
            now = time.time()

            if fist:
                label = "mutthi - ruka hua"
                last_scroll_y = None
            elif index_up and middle_up and not ring_up and not pinky_up and not p_now:
                label = "scroll"
                if last_scroll_y is not None:
                    dy = (last_scroll_y - wrist.y) * 2400
                    if abs(dy) > 24:
                        mouse(WHEEL, cx, cy, int(dy) & 0xFFFFFFFF)
                last_scroll_y = wrist.y
            else:
                last_scroll_y = None
                # Cursor follows the index fingertip, mapped from the middle of the camera view
                # to the whole screen, smoothed so it does not shake.
                tx = vx + int(min(1.0, max(0.0, (index.x - 0.12) / 0.76)) * vw)
                ty = vy + int(min(1.0, max(0.0, (index.y - 0.10) / 0.80)) * vh)
                cx += int((tx - cx) * 0.45); cy += int((ty - cy) * 0.45)
                mouse(MOVE | ABS, cx, cy)
                label = "cursor"
                if p_now and not pinch:
                    pinch, pinch_at = True, now
                elif p_now and pinch and not dragging and now - pinch_at > 0.35:
                    mouse(LDOWN | ABS, cx, cy); dragging = True; label = "pakda - drag"
                elif not p_now and pinch:
                    if dragging:
                        mouse(LUP | ABS, cx, cy); dragging = False; label = "chhoda"
                    elif now - last_click > 0.35:
                        mouse(LDOWN | ABS, cx, cy); mouse(LUP | ABS, cx, cy)
                        last_click = now; label = "click"
                    pinch = False
                if dragging:
                    label = "drag"
                if rp_now and not rpinch and now - last_click > 0.4:
                    mouse(RDOWN | ABS, cx, cy); mouse(RUP | ABS, cx, cy)
                    last_click = now; label = "right click"
                rpinch = rp_now
        small = cv2.resize(frame, (320, 180))
        cv2.putText(small, "ONE EYE GOD hand: " + label, (8, 22), cv2.FONT_HERSHEY_SIMPLEX, 0.55, (0, 0, 255), 2)
        cv2.imshow("ONE EYE GOD Hand Control", small)
        cv2.setWindowProperty("ONE EYE GOD Hand Control", cv2.WND_PROP_TOPMOST, 1)
        if cv2.waitKey(1) & 0xFF in (27, ord('q')):
            break
    if dragging:
        mouse(LUP | ABS, cx, cy)
    cap.release(); cv2.destroyAllWindows()
    print("GESTURE_OFF", flush=True)
    return 0

if __name__ == "__main__":
    if len(sys.argv) > 2 and sys.argv[1] == "snapshot":
        sys.exit(snapshot(sys.argv[2]))
    sys.exit(run())
