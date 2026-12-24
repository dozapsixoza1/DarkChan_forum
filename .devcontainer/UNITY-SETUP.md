# DZX Unity Personal activation from a phone

This Codespace provides a private browser-based Linux desktop. It is intended only to open Unity Hub and activate a legitimate Unity Personal license; it does not bypass Unity licensing.

1. Open the repository on GitHub while signed into the account that owns it.
2. Open **Code → Codespaces → Create codespace on main**. Choose the smallest available machine. Codespaces has a limited free monthly quota; stop or delete the Codespace when finished.
3. Wait for the Codespace to finish building. Open the forwarded **DZX remote desktop** port (6080) from the Ports tab. The noVNC page should show the Linux desktop.
4. In the Codespace terminal, run:
   `unityhub --no-sandbox`
5. Sign in to your own Unity account in Unity Hub. In **Preferences → Licenses**, choose **Add → Get a free Personal license**.
6. After activation, the license file should be at:
   `~/.local/share/unity3d/Unity/Unity_lic.ulf`
7. In the terminal, print the file with:
   `cat ~/.local/share/unity3d/Unity/Unity_lic.ulf`
   Copy the complete output privately. Do not post it in an issue, chat, or commit.
8. In the GitHub repository, open **Settings → Secrets and variables → Actions → New repository secret**. Create `UNITY_LICENSE` and paste the complete file contents. Create `UNITY_EMAIL` with the Unity account email and `UNITY_PASSWORD` with its password only if required by the current GameCI activation workflow.
9. Stop or delete the Codespace after use.

Important:
- Never send your Unity password, license file, or GitHub token to anyone, including ChatGPT.
- Keep the Codespace port private. Do not change its visibility to public.
- This setup has not yet been tested on this repository's Codespaces account; if GitHub refuses to create the Codespace or the desktop fails to start, stop and report the exact message.
- GitHub Free personal accounts include limited Codespaces compute/storage. Usage beyond the included quota is blocked if no payment method is configured.
