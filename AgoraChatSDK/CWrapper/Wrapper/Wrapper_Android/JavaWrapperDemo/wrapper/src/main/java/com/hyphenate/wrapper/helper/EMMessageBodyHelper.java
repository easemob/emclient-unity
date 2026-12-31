package com.hyphenate.wrapper.helper;

import com.hyphenate.chat.EMCmdMessageBody;
import com.hyphenate.chat.EMCombineMessageBody;
import com.hyphenate.chat.EMCustomMessageBody;
import com.hyphenate.chat.EMFileMessageBody;
import com.hyphenate.chat.EMImageMessageBody;
import com.hyphenate.chat.EMLocationMessageBody;
import com.hyphenate.chat.EMMessageBody;
import com.hyphenate.chat.EMNormalFileMessageBody;
import com.hyphenate.chat.EMTextMessageBody;
import com.hyphenate.chat.EMVideoMessageBody;
import com.hyphenate.chat.EMVoiceMessageBody;
import com.hyphenate.wrapper.util.EMHelper;

import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

import java.io.File;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;
import java.util.Map;

public class EMMessageBodyHelper {

    public static EMMessageBody bodyFromJson(JSONObject wrapperJson) throws JSONException {
        if (wrapperJson == null) return null;
        int type = wrapperJson.getInt("type");
        JSONObject inner = wrapperJson.has("body") && !wrapperJson.isNull("body")
                ? wrapperJson.getJSONObject("body")
                : wrapperJson;
        switch (type) {
            case 0:
                return textBodyFromJson(inner);
            case 1:
                return imageBodyFromJson(inner);
            case 2:
                return videoBodyFromJson(inner);
            case 3:
                return localBodyFromJson(inner);
            case 4:
                return voiceBodyFromJson(inner);
            case 5:
                return fileBodyFromJson(inner);
            case 6:
                return cmdBodyFromJson(inner);
            case 7:
                return customBodyFromJson(inner);
            case 8:
                return combineBodyFromJson(inner);
            default:
                return null;
        }
    }

    public static JSONObject bodyToWrapperJson(EMMessageBody body) throws JSONException {
        if (body == null) return null;
        JSONObject wrapper = new JSONObject();
        if (body instanceof EMTextMessageBody) {
            wrapper.put("body", textBodyToJson((EMTextMessageBody) body));
            wrapper.put("type", 0);
        } else if (body instanceof EMImageMessageBody) {
            wrapper.put("body", imageBodyToJson((EMImageMessageBody) body));
            wrapper.put("type", 1);
        } else if (body instanceof EMVideoMessageBody) {
            wrapper.put("body", videoBodyToJson((EMVideoMessageBody) body));
            wrapper.put("type", 2);
        } else if (body instanceof EMLocationMessageBody) {
            wrapper.put("body", localBodyToJson((EMLocationMessageBody) body));
            wrapper.put("type", 3);
        } else if (body instanceof EMVoiceMessageBody) {
            wrapper.put("body", voiceBodyToJson((EMVoiceMessageBody) body));
            wrapper.put("type", 4);
        } else if (body instanceof EMNormalFileMessageBody) {
            wrapper.put("body", fileBodyToJson((EMNormalFileMessageBody) body));
            wrapper.put("type", 5);
        } else if (body instanceof EMCmdMessageBody) {
            wrapper.put("body", cmdBodyToJson((EMCmdMessageBody) body));
            wrapper.put("type", 6);
        } else if (body instanceof EMCustomMessageBody) {
            wrapper.put("body", customBodyToJson((EMCustomMessageBody) body));
            wrapper.put("type", 7);
        } else if (body instanceof EMCombineMessageBody) {
            wrapper.put("body", combineBodyToJson((EMCombineMessageBody) body));
            wrapper.put("type", 8);
        } else {
            return null;
        }
        return wrapper;
    }

    public static JSONObject bodyToJson(EMMessageBody body) throws JSONException {
        JSONObject data = new JSONObject();
        data.put("operationCount", body.operationCount());
        data.put("operationTime", body.operationTime());
        data.put("operatorId", body.operatorId());
        return data;
    }

    public static EMTextMessageBody textBodyFromJson(JSONObject json) throws JSONException {
        String content = json.optString("content", "");
        List<String> list = new ArrayList<>();
        if (json.has("targetLanguages") && !json.isNull("targetLanguages")) {
            JSONArray ja = json.getJSONArray("targetLanguages");
            for (int i = 0; i < ja.length(); i++) {
                list.add(ja.getString(i));
            }
        }
        EMTextMessageBody body = new EMTextMessageBody(content);
        body.setTargetLanguages(list);
        return body;
    }

    public static JSONObject textBodyToJson(EMTextMessageBody body) throws JSONException {
        if (body == null) return null;
        JSONObject data = bodyToJson(body);
        data.put("content", body.getMessage());
        if (body.getTargetLanguages() != null) {
            data.put("targetLanguages", EMHelper.stringListToJsonArray(body.getTargetLanguages()));
        }
        if (body.getTranslations() != null) {
            JSONObject map = new JSONObject();
            List<EMTextMessageBody.EMTranslationInfo> list = body.getTranslations();
            for (int i = 0; i < list.size(); ++i) {
                String key = list.get(i).languageCode;
                String value = list.get(i).translationText;
                map.put(key, value);
            }
            data.put("translations", map);
        }
        return data;
    }

    public static EMLocationMessageBody localBodyFromJson(JSONObject json) throws JSONException {
        double latitude = json.getDouble("latitude");
        double longitude = json.getDouble("longitude");
        String address = json.has("address") ? json.optString("address", null) : null;
        String buildingName = json.has("buildingName") ? json.optString("buildingName", null) : null;
        return new EMLocationMessageBody(address, latitude, longitude, buildingName);
    }

    public static JSONObject localBodyToJson(EMLocationMessageBody body) throws JSONException {
        if (body == null) return null;
        JSONObject data = bodyToJson(body);
        data.put("latitude", body.getLatitude());
        data.put("longitude", body.getLongitude());
        data.put("buildingName", body.getBuildingName());
        data.put("address", body.getAddress());
        return data;
    }

    public static EMCmdMessageBody cmdBodyFromJson(JSONObject json) throws JSONException {
        String action = json.optString("action", "");
        boolean deliverOnlineOnly = json.optBoolean("deliverOnlineOnly", false);
        EMCmdMessageBody body = new EMCmdMessageBody(action);
        body.deliverOnlineOnly(deliverOnlineOnly);
        return body;
    }

    public static JSONObject cmdBodyToJson(EMCmdMessageBody body) throws JSONException {
        if (body == null) return null;
        JSONObject data = bodyToJson(body);
        data.put("deliverOnlineOnly", body.isDeliverOnlineOnly());
        data.put("action", body.action());
        return data;
    }

    public static EMCustomMessageBody customBodyFromJson(JSONObject json) throws JSONException {
        String event = json.optString("event", "");
        EMCustomMessageBody body = new EMCustomMessageBody(event);

        if (json.has("params") && json.get("params") != JSONObject.NULL) {
            JSONObject jsonObject = json.getJSONObject("params");
            Map<String, String> params = new HashMap<>();
            Iterator<String> iterator = jsonObject.keys();
            while (iterator.hasNext()) {
                String key = iterator.next();
                params.put(key, jsonObject.getString(key));
            }
            body.setParams(params);
        }
        return body;
    }

    public static JSONObject customBodyToJson(EMCustomMessageBody body) throws JSONException {
        if (body == null) return null;
        JSONObject data = bodyToJson(body);
        data.put("event", body.event());
        if (body.getParams() != null) {
            JSONObject jsonObject = new JSONObject();
            for (Map.Entry<String, String> entry : body.getParams().entrySet()) {
                jsonObject.put(entry.getKey(), entry.getValue());
            }
            data.put("params", jsonObject);
        }
        return data;
    }

    public static EMFileMessageBody fileBodyFromJson(JSONObject json) throws JSONException {
        String localPath = json.optString("localPath", "");
        File file = new File(localPath);

        EMNormalFileMessageBody body = new EMNormalFileMessageBody(file);
        if (json.has("displayName")) {
            body.setFileName(json.optString("displayName", ""));
        }
        if (json.has("remotePath")) {
            body.setRemoteUrl(json.optString("remotePath", ""));
        }
        if (json.has("secret")) {
            body.setSecret(json.optString("secret", ""));
        }
        if (json.has("fileStatus")) {
            body.setDownloadStatus(downloadStatusFromInt(json.optInt("fileStatus", 3)));
        }
        if (json.has("fileSize")) {
            body.setFileLength(json.optLong("fileSize", 0L));
        }

        return body;
    }

    public static JSONObject fileBodyToJson(EMNormalFileMessageBody body) throws JSONException {
        if (body == null) return null;
        JSONObject data = bodyToJson(body);
        data.put("localPath", body.getLocalUrl());
        data.put("fileSize", body.getFileSize());
        data.put("displayName", body.getFileName());
        data.put("remotePath", body.getRemoteUrl());
        data.put("secret", body.getSecret());
        data.put("fileStatus", downloadStatusToInt(body.downloadStatus()));
        // Note: EMFileMessageBody in Android SDK 5.3.0 does not expose a public getUuid() getter.
        return data;
    }

    public static EMImageMessageBody imageBodyFromJson(JSONObject json) throws JSONException {
        String localPath = json.optString("localPath", "");
        File file = new File(localPath);

        EMImageMessageBody body = new EMImageMessageBody(file);
        if (json.has("displayName")) {
            body.setFileName(json.optString("displayName", ""));
        }
        if (json.has("remotePath")) {
            body.setRemoteUrl(json.optString("remotePath", ""));
        }
        if (json.has("secret")) {
            body.setSecret(json.optString("secret", ""));
        }
        if (json.has("thumbnailLocalPath")) {
            body.setThumbnailLocalPath(json.optString("thumbnailLocalPath", ""));
        }
        if (json.has("thumbnailRemotePath")) {
            body.setThumbnailUrl(json.optString("thumbnailRemotePath", ""));
        }
        if (json.has("thumbnailSecret")) {
            body.setThumbnailSecret(json.optString("thumbnailSecret", ""));
        }
        if (json.has("bigImageLocalPath") && !json.optString("bigImageLocalPath", "").isEmpty()) {
            body.setBigImageLocalUrl(json.optString("bigImageLocalPath"));
        }
        if (json.has("fileSize")) {
            body.setFileLength(json.optLong("fileSize", 0L));
        }
        if (json.has("width") && json.has("height")) {
            int width = json.optInt("width", 0);
            int height = json.optInt("height", 0);
            body.setSize(width, height);
        }
        if (json.has("thumbnailWidth") && json.has("thumbnailHeight")) {
            int tw = json.optInt("thumbnailWidth", 0);
            int th = json.optInt("thumbnailHeight", 0);
            if (tw > 0 || th > 0) {
                body.setThumbnailSize(tw, th);
            }
        }
        if (json.has("sendOriginalImage")) {
            body.setSendOriginalImage(json.optBoolean("sendOriginalImage", false));
        } else if (json.has("imageType")) {
            // C# ImageType: Unknown = 0, Original = 1, Big = 2
            int imageType = json.optInt("imageType", 0);
            if (imageType == 1) {
                body.setSendOriginalImage(true);
            } else if (imageType == 2) {
                body.setSendOriginalImage(false);
            }
        }
        if (json.has("isGif")) {
            body.setGif(json.optBoolean("isGif", false));
        }
        if (json.has("fileStatus")) {
            body.setDownloadStatus(downloadStatusFromInt(json.optInt("fileStatus", 3)));
        }
        if (json.has("thumbnailStatus")) {
            body.setThumbnailDownloadStatus(downloadStatusFromInt(json.optInt("thumbnailStatus", 3)));
        }

        return body;
    }

    public static JSONObject imageBodyToJson(EMImageMessageBody body) throws JSONException {
        if (body == null) return null;
        JSONObject data = bodyToJson(body);
        data.put("localPath", body.getLocalUrl());
        data.put("displayName", body.getFileName());
        data.put("remotePath", body.getRemoteUrl());
        data.put("secret", body.getSecret());
        data.put("fileStatus", downloadStatusToInt(body.downloadStatus()));
        data.put("thumbnailLocalPath", body.thumbnailLocalPath());
        data.put("thumbnailRemotePath", body.getThumbnailUrl());
        data.put("thumbnailSecret", body.getThumbnailSecret());
        data.put("thumbnailStatus", downloadStatusToInt(body.thumbnailDownloadStatus()));
        data.put("height", body.getHeight());
        data.put("width", body.getWidth());
        boolean isOriginal = body.isOriginalImage();
        data.put("sendOriginalImage", isOriginal);
        data.put("isGif", body.isGif());
        data.put("fileSize", body.getFileSize());
        data.put("bigImageLocalPath", body.getBigImageLocalUrl() != null ? body.getBigImageLocalUrl() : "");
        data.put("bigImageRemotePath", body.getBigImageRemoteUrl() != null ? body.getBigImageRemoteUrl() : "");
        data.put("bigImageStatus", downloadStatusToInt(body.getBigImageDownloadStatus()));
        // C# ImageType: Unknown = 0, Original = 1, Big = 2
        data.put("imageType", isOriginal ? 1 : 2);
        return data;
    }

    public static EMVideoMessageBody videoBodyFromJson(JSONObject json) throws JSONException {
        String localPath = json.optString("localPath", "");
        int duration = json.optInt("duration", 0);
        EMVideoMessageBody body = new EMVideoMessageBody(localPath, null, duration, 0);

        if (json.has("thumbnailRemotePath")) {
            body.setThumbnailUrl(json.optString("thumbnailRemotePath", ""));
        }
        if (json.has("thumbnailLocalPath")) {
            body.setLocalThumb(json.optString("thumbnailLocalPath", ""));
        }
        if (json.has("thumbnailSecret")) {
            body.setThumbnailSecret(json.optString("thumbnailSecret", ""));
        }
        if (json.has("displayName")) {
            body.setFileName(json.optString("displayName", ""));
        }
        if (json.has("remotePath")) {
            body.setRemoteUrl(json.optString("remotePath", ""));
        }
        if (json.has("secret")) {
            body.setSecret(json.optString("secret", ""));
        }
        if (json.has("fileSize")) {
            body.setVideoFileLength(json.optLong("fileSize", 0L));
        }
        if (json.has("fileStatus")) {
            body.setDownloadStatus(downloadStatusFromInt(json.optInt("fileStatus", 3)));
        }
        if (json.has("width") && json.has("height")) {
            int width = json.optInt("width", 0);
            int height = json.optInt("height", 0);
            body.setThumbnailSize(width, height);
        }

        return body;
    }

    public static JSONObject videoBodyToJson(EMVideoMessageBody body) throws JSONException {
        if (body == null) return null;
        JSONObject data = bodyToJson(body);
        data.put("localPath", body.getLocalUrl());
        data.put("thumbnailLocalPath", body.getLocalThumbUri());
        data.put("duration", body.getDuration());
        data.put("thumbnailRemotePath", body.getThumbnailUrl());
        data.put("thumbnailSecret", body.getThumbnailSecret());
        data.put("thumbnailStatus", downloadStatusToInt(body.thumbnailDownloadStatus()));
        data.put("displayName", body.getFileName());
        data.put("height", body.getThumbnailHeight());
        data.put("width", body.getThumbnailWidth());
        data.put("remotePath", body.getRemoteUrl());
        data.put("fileStatus", downloadStatusToInt(body.downloadStatus()));
        data.put("secret", body.getSecret());
        data.put("fileSize", body.getVideoFileLength());

        return data;
    }

    public static EMVoiceMessageBody voiceBodyFromJson(JSONObject json) throws JSONException {
        String localPath = json.optString("localPath", "");
        File file = new File(localPath);
        int duration = json.optInt("duration", 0);
        EMVoiceMessageBody body = new EMVoiceMessageBody(file, duration);
        if (json.has("fileStatus")) {
            body.setDownloadStatus(downloadStatusFromInt(json.optInt("fileStatus", 3)));
        }
        if (json.has("displayName")) {
            body.setFileName(json.optString("displayName", ""));
        }
        if (json.has("secret")) {
            body.setSecret(json.optString("secret", ""));
        }
        if (json.has("remotePath")) {
            body.setRemoteUrl(json.optString("remotePath", ""));
        }
        if (json.has("fileSize")) {
            body.setFileLength(json.optLong("fileSize", 0L));
        }

        return body;
    }

    public static JSONObject voiceBodyToJson(EMVoiceMessageBody body) throws JSONException {
        if (body == null) return null;
        JSONObject data = bodyToJson(body);
        data.put("localPath", body.getLocalUrl());
        data.put("duration", body.getLength());
        data.put("displayName", body.getFileName());
        data.put("remotePath", body.getRemoteUrl());
        data.put("fileStatus", downloadStatusToInt(body.downloadStatus()));
        data.put("secret", body.getSecret());
        data.put("fileSize", body.getFileSize());
        String text = body.getText();
        data.put("text", text != null ? text : "");
        return data;
    }

    public static EMCombineMessageBody combineBodyFromJson(JSONObject json) throws JSONException {
        String title = json.has("title") ? json.optString("title") : null;
        String summary = json.has("summary") ? json.optString("summary") : null;
        String compatibleText = json.has("compatibleText") ? json.optString("compatibleText") : null;
        List<String> msgList = EMHelper.stringListFromJsonArray(json.optJSONArray("messageList"));

        String remotePath = json.has("remotePath") ? json.optString("remotePath") : null;
        String secret = json.has("secret") ? json.optString("secret") : null;
        String localPath = json.has("localPath") ? json.optString("localPath") : null;

        EMCombineMessageBody body = new EMCombineMessageBody(title, summary, compatibleText, msgList);
        body.setRemoteUrl(remotePath);
        body.setSecret(secret);
        body.setLocalUrl(localPath);
        return body;
    }

    public static JSONObject combineBodyToJson(EMCombineMessageBody body) throws JSONException {
        if (body == null) return null;
        JSONObject jo = bodyToJson(body);
        jo.put("remotePath", body.getRemoteUrl());
        jo.put("secret", body.getSecret());
        jo.put("localPath", body.getLocalUrl());
        jo.put("title", body.getTitle());
        jo.put("summary", body.getSummary());
        jo.put("compatibleText", body.getCompatibleText());
        return jo;
    }

    public static EMFileMessageBody.EMDownloadStatus downloadStatusFromInt(int downloadStatus) {
        switch (downloadStatus) {
            case 0:
                return EMFileMessageBody.EMDownloadStatus.DOWNLOADING;
            case 1:
                return EMFileMessageBody.EMDownloadStatus.SUCCESSED;
            case 2:
                return EMFileMessageBody.EMDownloadStatus.FAILED;
            case 3:
                return EMFileMessageBody.EMDownloadStatus.PENDING;
        }
        return EMFileMessageBody.EMDownloadStatus.PENDING;
    }

    public static int downloadStatusToInt(EMFileMessageBody.EMDownloadStatus downloadStatus) {
        if (downloadStatus == null) return 3;
        switch (downloadStatus) {
            case DOWNLOADING:
                return 0;
            case SUCCESSED:
                return 1;
            case FAILED:
                return 2;
            case PENDING:
                return 3;
        }
        return 3;
    }
}
