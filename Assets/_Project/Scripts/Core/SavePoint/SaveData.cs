using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    // 이어하기 위치
    public string sceneName;
    public string spawnPointName;

    // 게임 공통 데이터

    // Puzzle 1
    public bool hasOpenedMap = false; //지도 오픈 여부
    public bool hasOpenedLetter1 = false; // 첫 번째 편지 오픈 여부
    public bool hasShownLetter1Dialogue = false; // 편지 대사
    public bool hasOpenedMoniter = false; // 모니터 오픈 여부
    public bool hasShownMoniterDialogue = false;//모니터 대사
   
    // Puzzle 2
    public bool hasOpenedControlRoomDoor = false;

    public bool hasOpenedDoorlock = false; // 처음 도어락 오픈 여부
    public bool hasSolvedWallPuzzle = false; // 벽 퍼즐

    public bool hasOpenedLetter2 = false; // 두 번째 편지 오픈 여부 

    // Scene 3 ~ 6 클리어 여부
    public bool isScene3Cleared = false; // 중앙 통제실 레버 퍼즐
    public bool hasOpenedLetter3 = false; // 세 번째 편지 오픈 여부 
    public bool isScene4Cleared = false; // 스도쿠
    public bool isScene4LetterRead = false; // Scene4 편지 읽음 여부 (도어락 표시)
    public bool hasOpenedLetter4 = false; // 네 번째 편지 오픈 여부 
    public bool isScene5Cleared = false; // 기록실 비밀번호
    public bool hasOpenedLetter5 = false; // 다섯 번째 편지 오픈 여부 
    public bool isScene6Cleared = false; // 격납고 미로
    public bool hasOpenedLetter6 = false; // 여섯 번째 편지 오픈 여부 

    // 필요한 데이터 계속 추가
}
