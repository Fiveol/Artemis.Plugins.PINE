using System;
using System.Collections.Generic;
using Artemis.Core.Modules;
using Serilog;

namespace Artemis.Plugins.PINE
{
    public class PineModule : Module<PineDataModel>
    {
        private readonly ILogger _logger;
        private PineClient? _pine;
        private bool _connected;
        private bool _gameIdRead;

        private IGameReader? _reader;

        private double _retryTimer = 0;
        private const double RetryInterval = 5.0;

        public PineModule(ILogger logger)
        {
            _logger = logger;
        }

        public override List<IModuleActivationRequirement>? ActivationRequirements
            => null;

        public override void Enable()
        {
            _logger.Information("PINE module enabled");
            _logger.Information("Connecting to PCSX2 PINE...");

            try
            {
                _pine = new PineClient("127.0.0.1", 28011);
                _connected = true;
                _logger.Information("Connected to PCSX2 PINE");
            }
            catch (Exception ex)
            {
                _connected = false;
                _logger.Error("Failed to connect to PINE: {Message}", ex.Message);
            }
        }

        public override void Disable()
        {
            _logger.Information("PINE module disabled");
            _pine?.Dispose();
        }

        public override void Update(double deltaTime)
        {
            if (!_connected || _pine == null)
                return;

            if (!_gameIdRead)
            {
                _retryTimer += deltaTime;

                if (_retryTimer >= RetryInterval)
                {
                    _retryTimer = 0;

                    try
                    {
                        _logger.Information("Attempting to read Game ID...");
                        DataModel.GameId = _pine.GetGameId();
                        DataModel.GameName = GameInfo.GetGameName(DataModel.GameId);
                        _gameIdRead = true;

                        _logger.Information("Detected Game ID: {GameId} ({GameName})",
                            DataModel.GameId, DataModel.GameName);

                        _reader = GameInfo.CreateReader(DataModel.GameId, _pine, DataModel);

                        if (_reader != null)
                            _logger.Information("Loaded game reader for {GameName}", DataModel.GameName);
                        else
                            _logger.Warning("No reader available for {GameId}", DataModel.GameId);
                    }
                    catch (Exception ex)
                    {
                        _logger.Warning("Failed to read Game ID: {Message}", ex.Message);
                    }
                }

                return;
            }

            try
            {
                _reader?.Update();
            }
            catch (Exception ex)
            {
                _connected = false;
                _pine.Dispose();
                _logger.Error("Lost connection to PINE during update: {Message}", ex.Message);
            }
        }
    }
}