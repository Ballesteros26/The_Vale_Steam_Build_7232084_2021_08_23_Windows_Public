using UnityEngine;

public class CinemaPlayerState : PlayerState
{
	public override void ExitState()
	{
		base.ExitState();
		_player.CinemaMove.Request = false;
	}

	public override void UpdateState()
	{
		Player.CinemaMoveRequest cinemaMove = _player.CinemaMove;
		if (!cinemaMove.Request)
		{
			return;
		}
		float num = Vector3.Distance(cinemaMove.Destination.position, _player.transform.position);
		float num2 = Mathf.Pow(cinemaMove.CurrentSpeed, 2f) / (2f * _player.MoveDamp);
		if (num <= num2)
		{
			cinemaMove.CurrentSpeed = Mathf.Max(0f, cinemaMove.CurrentSpeed - _player.MoveDamp * Time.deltaTime);
			if (cinemaMove.CurrentSpeed == 0f)
			{
				cinemaMove.Request = false;
			}
		}
		else
		{
			cinemaMove.CurrentSpeed = Mathf.Min(cinemaMove.MaxMoveSpeed, cinemaMove.CurrentSpeed + _player.MoveDamp * Time.deltaTime);
		}
		if (cinemaMove.Destination.position - _player.transform.position != Vector3.zero)
		{
			Quaternion quaternion = Quaternion.LookRotation(cinemaMove.Destination.position - _player.transform.position);
			if (_player.transform.rotation != quaternion)
			{
				_player.transform.rotation = Quaternion.RotateTowards(_player.transform.rotation, quaternion, cinemaMove.RotateSpeed * Time.deltaTime);
			}
		}
		if (_player.transform.position != cinemaMove.Destination.position)
		{
			_player.transform.position = Vector3.MoveTowards(_player.transform.position, cinemaMove.Destination.position, cinemaMove.CurrentSpeed * Time.deltaTime);
		}
	}
}
