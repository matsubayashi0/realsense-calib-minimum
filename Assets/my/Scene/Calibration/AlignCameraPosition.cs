using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlignCameraPosition : MonoBehaviour
{
    public Preprocessor preprocessor = null;
    public LoadCameraPosition loadCameraPosition = null;
    List<Matrix4x4> matrix = new List<Matrix4x4>();
    int idCamera = 1;
    public float stepX = 0.01f;
    public float stepTheta = 0.01f;
    const float SaveCooldownSeconds = 0.5f;
    float lastSaveTime = -SaveCooldownSeconds;

    Vector3 transX, transY, transZ;
    Matrix4x4 rotX, rotY, rotZ;
    public KeyCode Xplus = KeyCode.A;
    public KeyCode Xminus = KeyCode.D;
    public KeyCode Yplus = KeyCode.W;
    public KeyCode Yminus = KeyCode.S;
    public KeyCode Zplus = KeyCode.Q;
    public KeyCode Zminus = KeyCode.E;
    public KeyCode RotXplus = KeyCode.U;
    public KeyCode RotXminus = KeyCode.J;
    public KeyCode RotYplus = KeyCode.Y;
    public KeyCode RotYminus = KeyCode.I;
    public KeyCode RotZplus = KeyCode.H;
    public KeyCode RotZminus = KeyCode.K;
    public KeyCode Save = KeyCode.Space;

    void Start()
    {
        RealsenseController.instance.getMatrix(matrix);
    }


    private void OnValidate()
    {
        rotX = Matrix4x4.Rotate(new Quaternion(Mathf.Sin(stepTheta / 2), 0, 0, Mathf.Cos(stepTheta / 2)));
        rotY = Matrix4x4.Rotate(new Quaternion(0, Mathf.Sin(stepTheta / 2), 0, Mathf.Cos(stepTheta / 2)));
        rotZ = Matrix4x4.Rotate(new Quaternion(0, 0, Mathf.Sin(stepTheta / 2), Mathf.Cos(stepTheta / 2)));
        transX = new Vector3(stepX, 0, 0);
        transY = new Vector3(0, stepX, 0);
        transZ = new Vector3(0, 0, stepX);
    }
    public void KeyInput(KeyCode key)
    {
        if (RealsenseController.instance == null) return;
        List<Matrix4x4> tmp = new List<Matrix4x4>();
        RealsenseController.instance.getMatrix(tmp);
        KeyInput(key, tmp);
        RealsenseController.instance.setMatrix(tmp);
        if (preprocessor != null)
        {
            for (int i = 0; i < tmp.Count; i++)
            {
                if (tmp[i] != matrix[i])
                {
                    preprocessor.SendParameter();
                    break;
                }
            }
        }
        matrix = tmp;
    }


    void MoveCameraIndividual(ref Matrix4x4 mat, ref Vector3 translate, ref Matrix4x4 rotate)
    {
        mat = rotate * mat;
        mat[0, 3] += translate[0];
        mat[1, 3] += translate[1];
        mat[2, 3] += translate[2];
    }


    void MoveCamera(List<Matrix4x4> matrix, Vector3 translate, Matrix4x4 rotate)
    {
        if(idCamera == 0)
        {
            for (int i = 0; i < matrix.Count; i++)
            {
                var mat = matrix[i];
                MoveCameraIndividual(ref mat, ref translate, ref rotate);
                matrix[i] = mat;
            }

        }
        else if (idCamera <= matrix.Count)
        {
            var mat = matrix[idCamera - 1];
            MoveCameraIndividual(ref mat, ref translate, ref rotate);
            matrix[idCamera - 1] = mat;
        }
    }


    public string GetInfomationDevice()
    {
        string str = "";
        if (idCamera == 0)
            str += "Camera ID: All\n";
        else if (idCamera <= matrix.Count)
        {
            str += "Camera ID: " + idCamera + "\n";
            str += "Color: "  + preprocessor.GetColorString(idCamera - 1) + "\n";
            str += "Serial Number: " + RealsenseController.instance.getSerialNumber()[idCamera-1] + "\n";
        }
        else
            str += "Camera ID: " + idCamera + " out of range\n";
        return str;
    }

    public string GetInfomationInstruction()
    {
        string str = "";
        str += "X+: " + Xplus + ",  X-: " + Xminus +  "\n";
        str += "Y+: " + Yplus + ",  Y-: " + Yminus + "\n";
        str += "Z+: " + Zplus + ",  Z-: " + Zminus + "\n";
        str += "RotX+: " + RotXplus + ",  RotX-: " + RotXminus + "\n";
        str += "RotY+: " + RotYplus + ",  RotY-: " + RotYminus + "\n";
        str += "RotZ+: " + RotZplus + ",  RotZ-: " + RotZminus + "\n";
        str += "Save: " + Save + "\n";
        return str;
    }

    public bool UsedKey(KeyCode key)
    {
        if (key == Xplus || key == Xminus || key == Yplus || key == Yminus ||
            key == Zplus || key == Zminus || key == RotXplus || key == RotXminus ||
            key == RotYplus || key == RotYminus || key == RotZplus || key == RotZminus ||
            key == Save || key == KeyCode.Alpha0 || key == KeyCode.Alpha1 || key == KeyCode.Alpha2
            || key == KeyCode.Alpha3 || key == KeyCode.Alpha4 || key == KeyCode.Alpha5 || key == KeyCode.Alpha6
            || key == KeyCode.Alpha7 || key == KeyCode.Alpha8)
            return true;
        else
            return false;

    }

    void SaveCameraPosition()
    {
        if (Time.realtimeSinceStartup - lastSaveTime < SaveCooldownSeconds) return;
        lastSaveTime = Time.realtimeSinceStartup;

        if (loadCameraPosition != null)
            loadCameraPosition.Save();

        RSC_Multi controller = RealsenseController.instance as RSC_Multi;
        if (controller == null) return;

        controller.SaveMatrix();
    }

    void KeyInput(KeyCode key, List<Matrix4x4> matrix)
    {
        if (key == KeyCode.Alpha0)
        {
            idCamera = 0;
        }
        if (key == KeyCode.Alpha1)
        {
            idCamera = 1;
        }
        if (key == KeyCode.Alpha2)
        {
            idCamera = 2;
        }
        if (key == KeyCode.Alpha3)
        {
            idCamera = 3;
        }
        if (key == KeyCode.Alpha4)
        {
            idCamera = 4;
        }
        if (key == KeyCode.Alpha5)
        {
            idCamera = 5;
        }
        if (key == KeyCode.Alpha6)
        {
            idCamera = 6;
        }
        if (key == KeyCode.Alpha7)
        {
            idCamera = 7;
        }
        if (key == KeyCode.Alpha8)
        {
            idCamera = 8;
        }
        if (key == Xplus)
        {
            MoveCamera(matrix, transX, Matrix4x4.identity);
        }
        if (key == Xminus)
        {
            MoveCamera(matrix, -transX, Matrix4x4.identity);
        }
        if (key == Yplus)
        {
            MoveCamera(matrix, transY, Matrix4x4.identity);
        }
        if (key == Yminus)
        {
            MoveCamera(matrix, -transY, Matrix4x4.identity);
        }
        if (key == Zminus)
        {
            MoveCamera(matrix, -transZ, Matrix4x4.identity);
        }
        if (key == Zplus)
        {
            MoveCamera(matrix, transZ, Matrix4x4.identity);
        }
        if (key == RotZminus)
        {
            MoveCamera(matrix, Vector3.zero, rotZ.transpose);
        }
        if (key == RotZplus)
        {
            MoveCamera(matrix, Vector3.zero, rotZ);
        }
        if (key == RotXminus)
        {
            MoveCamera(matrix, Vector3.zero, rotX.transpose);
        }
        if (key == RotXplus)
        {
            MoveCamera(matrix, Vector3.zero, rotX);
        }
        if (key == RotYminus)
        {
            MoveCamera(matrix, Vector3.zero, rotY.transpose);
        }
        if (key == RotYplus)
        {
            MoveCamera(matrix, Vector3.zero, rotY);
        }
        if (key == Save)
        {
            SaveCameraPosition();
        }
    }
}
