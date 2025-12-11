
import os
import sys

USER_CONFIG_DIR = os.path.expanduser("~/config/artej/")

def load_dotfiles():
    """Загружает dotfiles для WM и Shell."""
    wm_config = os.path.join(USER_CONFIG_DIR, "wm.conf")
    shell_config = os.path.join(USER_CONFIG_DIR, "shell.conf")

    if not os.path.exists(wm_config):
        print("ERROR: wm.conf not found. Window Manager will run with default (broken) settings.")
        return False
    
    print(f"[ OK ] Loaded {wm_config}. Hotkeys configured.")
    os.system(f"run ConfigLoader.cs {wm_config}") 
    return True

if __name__ == "__main__":
    if load_dotfiles():
        print("Dotfiles loaded. You may now 'run WindowMgr.cs'")
    else:
        print("FATAL: Cannot continue without proper configuration. Please edit dotfiles.")
        sys.exit(1)