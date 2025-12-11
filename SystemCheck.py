
import os
import random

def check_status(service):
    """Имитирует проверку статуса сервиса (systemctl status)."""
    if service == "DisplaySrv":
        status = "active" if random.random() > 0.1 else "failed"
    else:
        status = random.choice(["active", "active", "active", "inactive"])
    
    return status

if __name__ == "__main__":
    print("\n--- Artej 67 System Status Report ---")
    
    print(f"Hostname: artej-pc")
    os.system("run Monitor.cs") 
    
    print("\n:: System Services Status")
    services_to_check = ["SysInit", "NetManager", "DisplaySrv", "AuthService"]
    for svc in services_to_check:
        status = check_status(svc)
        print(f"  {svc.ljust(12)}: {status}")
        
    if check_status("DisplaySrv") == "failed":
        print("\n!!! WARNING: DisplaySrv failed. Check logs (LogD) and ensure kernel modules are loaded.")
    