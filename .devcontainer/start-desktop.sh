#!/usr/bin/env bash
set -e

if ! pgrep -f "Xvfb :1" >/dev/null 2>&1; then
  Xvfb :1 -screen 0 1280x800x24 -ac +extension GLX +render -noreset >/tmp/dzx-xvfb.log 2>&1 &
fi

export DISPLAY=:1
sleep 2

if ! pgrep -f "xfce4-session" >/dev/null 2>&1; then
  dbus-launch --exit-with-session startxfce4 >/tmp/dzx-xfce.log 2>&1 &
fi

if ! pgrep -f "x11vnc.*5900" >/dev/null 2>&1; then
  x11vnc -display :1 -forever -shared -nopw -rfbport 5900 >/tmp/dzx-vnc.log 2>&1 &
fi

if ! pgrep -f "websockify.*6080" >/dev/null 2>&1; then
  websockify --web=/usr/share/novnc 6080 localhost:5900 >/tmp/dzx-novnc.log 2>&1 &
fi
