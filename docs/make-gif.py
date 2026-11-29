# Builds docs/charging.gif from the frames that `dotnet run --project probe -- icons docs` writes.
# Needs Pillow. 500 ms per frame, as the tray animation.
import sys
from pathlib import Path

from PIL import Image

docs = Path(sys.argv[1]) if len(sys.argv) > 1 else Path(__file__).resolve().parent
frames = [Image.open(docs / f"charging-{i}.png").convert("RGB") for i in range(4)]
frames[0].save(docs / "charging.gif", save_all=True, append_images=frames[1:], duration=500, loop=0)
