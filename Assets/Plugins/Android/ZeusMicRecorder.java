package com.zeus.bg;

import android.content.Context;
import android.content.pm.PackageManager;
import android.media.AudioFormat;
import android.media.AudioRecord;
import android.media.MediaRecorder;
import android.os.Build;
import java.util.ArrayList;

public class ZeusMicRecorder {
    private static volatile boolean recording = false;
    private static volatile int activeRate = 16000;
    private static volatile String lastError = "";
    private static AudioRecord audioRecord = null;
    private static Thread recThread = null;
    private static final Object LOCK = new Object();
    private static final ArrayList<short[]> chunks = new ArrayList<short[]>();
    private static int totalSamples = 0;

    public static boolean hasPermission(Context ctx) {
        if (ctx == null) return false;
        if (Build.VERSION.SDK_INT < 23) return true;
        try {
            return ctx.checkSelfPermission("android.permission.RECORD_AUDIO") == PackageManager.PERMISSION_GRANTED;
        } catch (Throwable t) {
            return false;
        }
    }

    public static String getLastError() {
        return lastError == null ? "" : lastError;
    }

    public static int getActiveRate() {
        return activeRate;
    }

    public static boolean isRecording() {
        return recording;
    }

    public static boolean start(Context ctx) {
        stopInternal();
        lastError = "";
        if (!hasPermission(ctx)) {
            lastError = "NO_PERM";
            return false;
        }

        int[] rates = new int[] { 16000, 44100, 8000 };
        int[] sources = new int[] {
            MediaRecorder.AudioSource.MIC,
            MediaRecorder.AudioSource.VOICE_RECOGNITION,
            MediaRecorder.AudioSource.VOICE_COMMUNICATION,
            MediaRecorder.AudioSource.DEFAULT
        };

        AudioRecord created = null;
        int chosenRate = 16000;
        int chosenBufBytes = 4096;

        for (int s = 0; s < sources.length && created == null; s++) {
            for (int r = 0; r < rates.length && created == null; r++) {
                int rate = rates[r];
                int minBuf = AudioRecord.getMinBufferSize(
                    rate,
                    AudioFormat.CHANNEL_IN_MONO,
                    AudioFormat.ENCODING_PCM_16BIT
                );
                if (minBuf <= 0) continue;
                int bufBytes = Math.max(minBuf * 2, rate);
                try {
                    AudioRecord ar = new AudioRecord(
                        sources[s],
                        rate,
                        AudioFormat.CHANNEL_IN_MONO,
                        AudioFormat.ENCODING_PCM_16BIT,
                        bufBytes
                    );
                    if (ar.getState() == AudioRecord.STATE_INITIALIZED) {
                        created = ar;
                        chosenRate = rate;
                        chosenBufBytes = bufBytes;
                    } else {
                        try { ar.release(); } catch (Throwable ignored) {}
                    }
                } catch (SecurityException se) {
                    lastError = "SEC_EXC";
                    return false;
                } catch (Throwable ignored) {
                }
            }
        }

        if (created == null) {
            lastError = "INIT_FAIL";
            return false;
        }

        synchronized (LOCK) {
            chunks.clear();
            totalSamples = 0;
        }
        audioRecord = created;
        activeRate = chosenRate;
        recording = true;

        try {
            audioRecord.startRecording();
        } catch (SecurityException se) {
            lastError = "SEC_EXC";
            stopInternal();
            return false;
        } catch (Throwable t) {
            lastError = "START_FAIL:" + t.getClass().getSimpleName();
            stopInternal();
            return false;
        }

        final int chunkShorts = Math.max(512, chosenBufBytes / 4);
        final int maxSamples = chosenRate * 7;
        final AudioRecord recRef = audioRecord;
        recThread = new Thread(new Runnable() {
            @Override
            public void run() {
                short[] buf = new short[chunkShorts];
                while (recording) {
                    int n = 0;
                    try {
                        n = recRef.read(buf, 0, buf.length);
                    } catch (Throwable t) {
                        break;
                    }
                    if (n > 0) {
                        short[] copy = new short[n];
                        System.arraycopy(buf, 0, copy, 0, n);
                        synchronized (LOCK) {
                            if (totalSamples < maxSamples) {
                                chunks.add(copy);
                                totalSamples += n;
                            }
                        }
                    } else {
                        try { Thread.sleep(10); } catch (InterruptedException ignored) { break; }
                    }
                }
            }
        }, "ZeusMicRec");
        recThread.setDaemon(true);
        recThread.start();
        return true;
    }

    private static void stopInternal() {
        recording = false;
        AudioRecord ar = audioRecord;
        audioRecord = null;
        if (ar != null) {
            try { ar.stop(); } catch (Throwable ignored) {}
        }
        Thread t = recThread;
        recThread = null;
        if (t != null) {
            try { t.join(250); } catch (Throwable ignored) {}
        }
        if (ar != null) {
            try { ar.release(); } catch (Throwable ignored) {}
        }
    }

    public static void cancel() {
        stopInternal();
        synchronized (LOCK) {
            chunks.clear();
            totalSamples = 0;
        }
    }

    public static short[] stopAndTakePcm16() {
        stopInternal();
        synchronized (LOCK) {
            if (totalSamples <= 0) {
                chunks.clear();
                return new short[0];
            }
            short[] out = new short[totalSamples];
            int pos = 0;
            for (int i = 0; i < chunks.size(); i++) {
                short[] c = chunks.get(i);
                System.arraycopy(c, 0, out, pos, c.length);
                pos += c.length;
            }
            chunks.clear();
            totalSamples = 0;
            return out;
        }
    }

    public static short[] pollLivePcm16() {
        synchronized (LOCK) {
            if (totalSamples < activeRate / 5) {
                return new short[0];
            }
            short[] out = new short[totalSamples];
            int pos = 0;
            for (int i = 0; i < chunks.size(); i++) {
                short[] c = chunks.get(i);
                System.arraycopy(c, 0, out, pos, c.length);
                pos += c.length;
            }
            chunks.clear();
            totalSamples = 0;
            return out;
        }
    }
}
