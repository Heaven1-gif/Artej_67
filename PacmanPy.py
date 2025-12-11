
import sys
import os

PACKAGES = {
    "wm-config": {"version": "1.0", "deps": ["DotfileLoader.py"]},
    "terminal-font": {"version": "2.1", "deps": []},
    "text-editor": {"version": "0.5", "deps": []},
}

def install(pkg_name):
    if pkg_name not in PACKAGES:
        print(f"error: package '{pkg_name}' not found.")
        print("hint: check AUR via AurHelper.py.")
        return

    pkg = PACKAGES[pkg_name]
    print(f"\nresolving dependencies...")
    for dep in pkg['deps']:
        print(f"-> checking dependency: {dep}")

    print(f"\n:: proceeding with installation of {pkg_name}-{pkg['version']}?")
    choice = input("[Y/n] ")
    if choice.lower() == 'y':
        print(f"[ OK ] {pkg_name} installed successfully.")
        os.system(f"run CleanupUtility.cs")
    else:
        print("Aborted.")

def sync():
    print(":: Synchronizing package databases...")
    os.system("run NetManager.cs") 
    print(" core is up to date")

if __name__ == "__main__":
    if len(sys.argv) < 2:
        print("error: no operation specified.")
        print("usage: python PacmanPy.py -S <package> | -Sy")
    elif sys.argv[1] == "-Sy":
        sync()
    elif sys.argv[1] == "-S" and len(sys.argv) > 2:
        install(sys.argv[2])