// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TChannelStatus : IMessage<TChannelStatus>
    {
        private static readonly MessageParser<TChannelStatus> _parser = new MessageParser<TChannelStatus>(() => new TChannelStatus());
        
        public static MessageParser<TChannelStatus> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TChannelStatus() { OnConstruction(); }

        partial void OnConstruction();

        private uint port_;
        public uint Port
        {
            get { return port_; }
            set { port_ = value; }
        }

        private uint status_;
        public uint Status
        {
            get { return status_; }
            set { status_ = value; }
        }

        public TChannelStatus Clone() { return new TChannelStatus(this); }

        public TChannelStatus(TChannelStatus other) : this()
        {
            port_ = other.port_;
            status_ = other.status_;
        }

        public override bool Equals(object other) { return Equals(other as TChannelStatus); }
        
        public bool Equals(TChannelStatus other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TChannelStatus other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
