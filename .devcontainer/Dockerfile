FROM mcr.microsoft.com/devcontainers/base:ubuntu-22.04

ENV DEBIAN_FRONTEND=noninteractive

RUN apt-get update && apt-get install -y --no-install-recommends \
    xfce4 xfce4-terminal dbus-x11 xvfb x11vnc novnc websockify \
    xterm curl ca-certificates gnupg wget fonts-dejavu xdg-utils \
    libgtk-3-0 libnss3 libasound2 libxss1 libxtst6 libgbm1 \
    libatk1.0-0 libatk-bridge2.0-0 libcups2 libx11-xcb1 \
    libxcomposite1 libxdamage1 libxrandr2 libxfixes3 \
    libxrender1 libxext6 libx11-6 libpango-1.0-0 libcairo2 \
    libfontconfig1 libfreetype6 libglib2.0-0 \
    && install -d -m 0755 /etc/apt/keyrings \
    && curl -fsSL https://hub.unity3d.com/linux/keys/public | gpg --dearmor -o /etc/apt/keyrings/unityhub.gpg \
    && printf 'Types: deb\nURIs: https://hub.unity3d.com/linux/repos/deb\nSuites: stable\nComponents: main\nSigned-By: /etc/apt/keyrings/unityhub.gpg\n' > /etc/apt/sources.list.d/unityhub.sources \
    && curl -fsSL https://dl.google.com/linux/linux_signing_key.pub | gpg --dearmor -o /etc/apt/keyrings/google-chrome.gpg \\\n    && printf 'Types: deb\\nURIs: https://dl.google.com/linux/chrome/deb/\\nSuites: stable\\nComponents: main\\nSigned-By: /etc/apt/keyrings/google-chrome.gpg\\n' > /etc/apt/sources.list.d/google-chrome.sources \\\n    && apt-get update && apt-get install -y --no-install-recommends unityhub google-chrome-stable \\
    && apt-get clean && rm -rf /var/lib/apt/lists/*

COPY start-desktop.sh /usr/local/bin/start-desktop
RUN chmod +x /usr/local/bin/start-desktop
