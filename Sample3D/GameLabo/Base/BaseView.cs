using CmnDxlib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DxLib.NET;
using static DxLib.NET.DX;

namespace GameLabo
{
    public partial class BaseView : IDisposable
    {
        public BaseView() 
        {
        
        }

        public virtual void Dispose() 
        {
        
        }

        public virtual void Draw()
        {

        }

        // カメラ位置（遠射影）
        public virtual void CameraUpdate(VECTOR targetPosition, VECTOR cameraDistance, float cameraAngleHorizon, float cameraAngleVertical, int CollModelNo = -1)
        {
            // カメラ位置
            float horizonRadian = Calc.DegreeToRadian(cameraAngleHorizon);
            float verticalRadian = Calc.DegreeToRadian(cameraAngleVertical);
            MATRIX rotYMatrix = MGetRotY(horizonRadian);
            MATRIX rotXMatrix = MGetRotX(verticalRadian);   // 垂直回転
            MATRIX combinedMatrix = MMult(rotXMatrix, rotYMatrix); // 行列の合成
            VECTOR rotatedOffset = VTransform(cameraDistance, combinedMatrix);
            VECTOR cameraPosition = VAdd(targetPosition, rotatedOffset);
            if ((CollModelNo == 0) || (CollModelNo == 1))
            {
                Physics.COLL_RESULT hit = StClass.DAT.physics.LineVsAABB_WithNormal(targetPosition, cameraPosition);
                if (hit.HitFlag == TRUE)
                {
                    if (hit.Distance < 0.5f)
                    {
                        cameraDistance.z = 0.5f; // 最小距離制限
                        rotatedOffset = VTransform(cameraDistance, combinedMatrix);
                        cameraPosition = VAdd(targetPosition, rotatedOffset);
                    }
                    else
                    {
                        cameraPosition = VGet(hit.HitPosition.x, hit.HitPosition.y + 0.1f, hit.HitPosition.z);
                    }
                }
            }

            // カメラ位置更新
            SetCameraPositionAndTarget_UpVecY(cameraPosition, targetPosition);
        }

        // カメラ位置（正射影）
        public virtual void CameraUpdate(VECTOR cameraPosition, VECTOR cameraOrthoArea, VECTOR orthoViewArea)
        {
            // カメラの位置と注視点をセット、注視点は原点
            SetCameraPositionAndTarget_UpVecY(VAdd(cameraOrthoArea, cameraPosition), VAdd(orthoViewArea, cameraPosition));
        }
    }
}
