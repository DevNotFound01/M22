// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCSendCombatZonePacket : IMessage<GCSendCombatZonePacket>
    {
        private static readonly MessageParser<GCSendCombatZonePacket> _parser = new MessageParser<GCSendCombatZonePacket>(() => new GCSendCombatZonePacket());
        
        public static MessageParser<GCSendCombatZonePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCSendCombatZonePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint sub_header_;
        public uint SubHeader
        {
            get { return sub_header_; }
            set { sub_header_ = value; }
        }

        private bool is_running_;
        public bool IsRunning
        {
            get { return is_running_; }
            set { is_running_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> data_infos_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> DataInfos { get { return data_infos_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> data_days_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> DataDays { get { return data_days_; } }

        public GCSendCombatZonePacket Clone() { return new GCSendCombatZonePacket(this); }

        public GCSendCombatZonePacket(GCSendCombatZonePacket other) : this()
        {
            sub_header_ = other.sub_header_;
            is_running_ = other.is_running_;
            data_infos_.Add(other.data_infos_);
            data_days_.Add(other.data_days_);
        }

        public override bool Equals(object other) { return Equals(other as GCSendCombatZonePacket); }
        
        public bool Equals(GCSendCombatZonePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCSendCombatZonePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
