About testing:

Only run those test that are *probably* affected by the latest changes made.
From time-to-time run all test, altough not often.

When testing with the test user, mainly rely on unit and integration tests, barely ever"free roam" during tests, but from time to time do it. Keep in mind to use as little computational power on this free roam step as possible. Rely on frontend and backend automated tests instead.

Use TypeScript instead of JavaScript if possible.

On compressing: keep architecture decisions and game logic in memory during compression. Debugging, balancing, fine-tuning and troubleshooting is not important.

At the end of each command, start both servers.

When generating Items or Tiles: prefer images from the unprocessed_* folders, and move them out once they are used. If they are a sprite/grid image, then split it first, and leave the unused split elements in the unprocessed folder.


Keep somewhere the scripts you used for image splitting and processing: try to reuse them as often as possible.

Do not keep running the servers, I will manually start them if I want to try it out
