// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCRespondChannelStatusPacket : IMessage<GCRespondChannelStatusPacket>
    {
        private static readonly MessageParser<GCRespondChannelStatusPacket> _parser = new MessageParser<GCRespondChannelStatusPacket>(() => new GCRespondChannelStatusPacket());
        
        public static MessageParser<GCRespondChannelStatusPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCRespondChannelStatusPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TChannelStatus> states_ = new Google.Protobuf.Collections.RepeatedField<TChannelStatus>();
        public Google.Protobuf.Collections.RepeatedField<TChannelStatus> States { get { return states_; } }

        private bool success_;
        public bool Success
        {
            get { return success_; }
            set { success_ = value; }
        }

        public GCRespondChannelStatusPacket Clone() { return new GCRespondChannelStatusPacket(this); }

        public GCRespondChannelStatusPacket(GCRespondChannelStatusPacket other) : this()
        {
            states_.Add(other.states_);
            success_ = other.success_;
        }

        public override bool Equals(object other) { return Equals(other as GCRespondChannelStatusPacket); }
        
        public bool Equals(GCRespondChannelStatusPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCRespondChannelStatusPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
