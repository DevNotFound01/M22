// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGRespondChannelStatusPacket : IMessage<DGRespondChannelStatusPacket>
    {
        private static readonly MessageParser<DGRespondChannelStatusPacket> _parser = new MessageParser<DGRespondChannelStatusPacket>(() => new DGRespondChannelStatusPacket());
        
        public static MessageParser<DGRespondChannelStatusPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGRespondChannelStatusPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TChannelStatus> states_ = new Google.Protobuf.Collections.RepeatedField<TChannelStatus>();
        public Google.Protobuf.Collections.RepeatedField<TChannelStatus> States { get { return states_; } }

        public DGRespondChannelStatusPacket Clone() { return new DGRespondChannelStatusPacket(this); }

        public DGRespondChannelStatusPacket(DGRespondChannelStatusPacket other) : this()
        {
            states_.Add(other.states_);
        }

        public override bool Equals(object other) { return Equals(other as DGRespondChannelStatusPacket); }
        
        public bool Equals(DGRespondChannelStatusPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGRespondChannelStatusPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
