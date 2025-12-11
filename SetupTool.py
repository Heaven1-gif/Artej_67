
import sys
import os

def partition_disks():
    print("\n[ FDISK EMULATION ]")
    print("This tool requires manual entry of partition blocks.")
    root_fs = input("Enter root filesystem type (e.g., ext4, btrfs): ")
    
    if root_fs not in ["ext4", "btrfs"]:
        print("FATAL ERROR: Unsupported FS type. Artej cannot proceed.")
        sys.exit(1)
        
    os.system(f"run Storage.cs") 
    print(f"[ OK ] Root partition mounted with {root_fs}.")

def set_hostname():
    hostname = input("Enter desired hostname (e.g., artej-laptop): ")
    print(f"[ OK ] Hostname set to '{hostname}'.")

if __name__ == "__main__":
    print("--- Artej 67 Initial Setup Wizard ---")
    print("WARNING: This is not a guided installation. Knowledge required.")
    
    try:
        partition_disks()
        set_hostname()
        print("\nSetup complete. Reboot required (type 'exit' in shell).")
    except Exception as e:
        print(f"A fatal error occurred: {e}")