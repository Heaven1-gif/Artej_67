
import sys
import random

def build_package(pkg_name):
    print(f"\n:: Searching AUR for {pkg_name}...")
    if pkg_name != "i3-clone-wm":
        print(f"error: package '{pkg_name}' not found in AUR.")
        return
        
    print("-> Found i3-clone-wm (Requires manual edit of PKGBUILD.py)")
    
    if random.choice([True, False]): 
        print(":: Preparing build environment...")
        print(":: Starting compilation...")
        print("error: failed to apply patch 'fix-display-issue'.")
        print("==> ERROR: Build failed. Check LogD for details.")
    else:
        print("[ OK ] Package built successfully.")
        print("hint: use 'python PacmanPy.py -U i3-clone-wm.tar.gz'")

if __name__ == "__main__":
    if len(sys.argv) < 2:
        print("usage: python AurHelper.py <package_name>")
    else:
        build_package(sys.argv[1])