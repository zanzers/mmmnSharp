import sys

def main():
    if len(sys.argv) > 1:
        msg = sys.argv[1]
        print(f"Nowell Python received the: {msg}")
    else:
        print("No message received")

if __name__ == "__main__":
    main()
