mergeInto(LibraryManager.library, {
  ZeusSyncFS: function () {
    try {
      if (typeof FS !== "undefined" && FS.syncfs) {
        FS.syncfs(false, function (err) {
          if (err) console.warn("[ZeusSyncFS] sync error:", err);
        });
      }
    } catch (e) {}
  }
});
